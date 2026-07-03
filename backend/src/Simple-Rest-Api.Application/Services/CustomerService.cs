using Simple_Rest_Api.Application.DTOs;
using Simple_Rest_Api.Application.Interfaces;
using Simple_Rest_Api.Application.Mapper;


namespace Simple_Rest_Api.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CustomerResponse>> GetCustomersAsync()
        {
            var customers = await _repository.GetAllAsync();
            return EntityMapper.Map(customers);
        }

        public async Task<CustomerResponse?> GetCustomerAsync(int id)
        {
            var customer = await _repository.GetByIdAsync(id);

            if (customer == null)
                return null;

            return EntityMapper.Map(customer);

        }

        public async Task<CustomerResponse> CreateCustomerAsync(CustomerRequest customerRequest)
        {
            var customerEntity = EntityMapper.Map(customerRequest);

            var customerEntityResult = await _repository.AddAsync(customerEntity);

            return EntityMapper.Map(customerEntityResult);
        }
            
        public async Task UpdateCustomerAsync(CustomerRequest customerRequest)
        {
            var customerEntity = EntityMapper.Map(customerRequest);
            await _repository.UpdateAsync(customerEntity);
        }

        public Task DeleteCustomerAsync(int id)
            => _repository.DeleteAsync(id);
    }
}