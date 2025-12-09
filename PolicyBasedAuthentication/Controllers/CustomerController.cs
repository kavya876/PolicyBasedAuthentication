using Interfaces.IManagers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace PolicyBasedAuthentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "AdminPolicy")]
    public class CustomerController : ControllerBase
    {
        private readonly IUserManager _userManager;
        public CustomerController(IUserManager userManager)
        {
            _userManager = userManager;
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAllCustomers()
        {
            var result = await _userManager.GetAllCustomersAsync();
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomerById(int id)
        {
            var result = await _userManager.GetCustomerByIdAsync(id);
            if (result.Success)
            {
                return Ok(result);
            }
            return NotFound(result);
        }
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> AddCustomer([FromBody] Models.DTOs.CustomerDto customerDto)
        {
            var result = await _userManager.AddCustomerAsync(customerDto);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpPatch]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> UpdateCustomer([FromBody] Models.DTOs.CustomerDto customerDto)
        {
            var result = await _userManager.UpdateCustomerAsync(customerDto);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var result = await _userManager.DeleteUserAsync(id);
            if (result.Success)
            {
                return Ok(result);
            }
            return NotFound(result);
        }
    }
}