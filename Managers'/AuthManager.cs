using DataAccess.Entities;
using Interfaces.IManager;
using Interfaces.IManagers;
using Managers.JwtTokenService;
using Microsoft.AspNetCore.Identity;
using Models.DTOs;

namespace Managers
{
    public class AuthManager : IAuthManager
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly TokenService _tokenService;
        private readonly IInMemoryStore _store;

        public AuthManager(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, TokenService tokenService, SignInManager<ApplicationUser> signInManager, IInMemoryStore store)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _tokenService = tokenService;
            _store = store;
            _signInManager = signInManager;
        }
        public async Task<Result> AssignRole(string userId, string role)
        {
            try
            {
                var userExist = await _userManager.FindByIdAsync(userId);
                if (userExist == null) return new Result { Success = false, Message = "User Not found" };
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(role));
                }
                // Invalidate any cached roles for this user
                _store.Remove($"roles_{userId}");
                var assign = await _userManager.AddToRoleAsync(userExist, role);
                return assign.Succeeded ? new Result { Success = true, Message = "Role Assigned" } : new Result { Success = false, Message = string.Join(", ", assign.Errors.Select(e => e.Description)) };
            }
            catch (Exception ex)
            {
                return new Result { Success = false, Message = ex.Message };
            }
        }
        public async Task<Result<AuthResponse>> LoginAsync(Login login)
        {
            try
            {
                var userExist = await _userManager.FindByEmailAsync(login.Email);
                if (userExist == null) { return new Result<AuthResponse> { Success = false, Message = "user Not Found" }; }
                if (userExist == null || !await _userManager.CheckPasswordAsync(userExist, login.Password))
                    return new Result<AuthResponse> { Success = false, Message = "Unauthorized User" };

                var cacheKey = $"roles_{userExist.Id}";
                List<string> roles;
                if (_store.TryGet<List<string>>(cacheKey, out var cachedRoles) && cachedRoles is not null)
                {
                    roles = cachedRoles;
                }
                else
                {
                    roles = (await _userManager.GetRolesAsync(userExist)).ToList();
                    _store.Set(cacheKey, roles, TimeSpan.FromMinutes(10));
                }

                // var accessToken = _tokenService.GenerateToken(userExist, roles);

                return new Result<AuthResponse> { Success = true, Message = "User login successfully", Data = new AuthResponse { Email = login!.Email, Roles = roles.ToList() } };
            }
            catch (Exception ex)
            {
                return new Result<AuthResponse> { Success = false, Message = ex.Message };
            }
        }


        public async Task<Result> Register(Register register)
        {
            var existingUser = await _userManager.FindByEmailAsync(register.Email);
            if (existingUser != null)
                return new Result { Success = false, Message = "User already registered." };

            var newUser = new ApplicationUser
            {
                FullName = register.FullName,
                Email = register.Email,
                UserName = register.Email,
                Age = register.Age,
                Department = register.Department
            };

            var createResult = await _userManager.CreateAsync(newUser, register.Password);
            if (!createResult.Succeeded)
                return new Result { Success = false, Message = string.Join(", ", createResult.Errors.Select(e => e.Description)) };

            if (!string.IsNullOrEmpty(register.Role))
            {
                if (!await _roleManager.RoleExistsAsync(register.Role))
                {
                    var roleResult = await _roleManager.CreateAsync(new IdentityRole(register.Role));
                    if (!roleResult.Succeeded)
                        return new Result { Success = false, Message = "Failed to create role." };
                }

                var addRoleResult = await _userManager.AddToRoleAsync(newUser, register.Role);
                if (!addRoleResult.Succeeded)
                    return new Result { Success = false, Message = "Failed to assign role." };
            }

            return new Result { Success = true, Message = "Registered successfully." };
        }

    }
}