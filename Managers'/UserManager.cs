using AutoMapper;
using DataAccess.Entities;
using Interfaces.IManager;
using Interfaces.IManagers;
using Interfaces.IRepository;
using Microsoft.AspNetCore.Identity;
using Models.DTOs;

namespace Managers
{
    public class UserManager : IUserManager
    {
        private readonly IGenericRepository<Customer> _customerRepository;
        private readonly IMapper _mapper;
        private readonly IInMemoryStore _store;
        public UserManager(IGenericRepository<Customer> customerRepository, IMapper mapper, IInMemoryStore store)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
            _store = store;
        }
        public async Task<Result> AddCustomerAsync(CustomerDto user)
        {
            var customer = _mapper.Map<Customer>(user);
            await _customerRepository.AddAsync(customer);
            _store.Remove("cusomers:all");
            return new Result { Success = true, Message = "Customer added successfully" };
        }

        public async Task<Result> DeleteUserAsync(int id)
        {
            var product = await _customerRepository.GetByIdAsync(id);
            if (product == null)
            {
                return new Result { Success = false, Message = "Customer not found" };
            }
            await _customerRepository.DeleteAsync(product);
            _store.Remove("cusomers:all");
            _store.Remove($"customer:{id}");
            return new Result { Success = true, Message = "Customer deleted successfully" };
        }

        public async Task<Result<List<CustomerDto>>> GetAllCustomersAsync()
        {

            const string cacheKey = "customers:all";
            if (_store.TryGet<List<CustomerDto>>(cacheKey, out var cached) && cached is not null)
            {
                return new Result<List<CustomerDto>> { Success = true, Data = cached };
            }

            var customers = await _customerRepository.GetAllAsync();
            var customerDtos = _mapper.Map<List<CustomerDto>>(customers);
            _store.Set(cacheKey, customerDtos, TimeSpan.FromMinutes(5));

            return new Result<List<CustomerDto>> { Success = true, Data = customerDtos };

        }

        public async Task<Result<CustomerDto>> GetCustomerByIdAsync(int id)
        {
            var cacheKey = $"customer:{id}";
            if (_store.TryGet<CustomerDto>(cacheKey, out var cache) && cache is not null)
            {
                return new Result<CustomerDto> { Success = true, Data = cache };
            }
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
            {
                return new Result<CustomerDto> { Success = false, Message = "Customer not found" };
            }
            var customerDto = _mapper.Map<CustomerDto>(customer);
            _store.Set(cacheKey, customerDto, TimeSpan.FromMinutes(5));
            return new Result<CustomerDto> { Success = true, Data = customerDto };
        }

        public async Task<Result> UpdateCustomerAsync(CustomerDto user)
        {
            var customer = await _customerRepository.GetByIdAsync(user.Id);
            if (customer == null)
            {
                return new Result { Success = false, Message = "Customer not found" };
            }
            _mapper.Map(user, customer);
            await _customerRepository.UpdateAsync(customer);
            _store.Remove("customers:all");
            _store.Remove($"customer:{user.Id}");
            return new Result { Success = true, Message = "Customer updated successfully" };
        }
    }
}