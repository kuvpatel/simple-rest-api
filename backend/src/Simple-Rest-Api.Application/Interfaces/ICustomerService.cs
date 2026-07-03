using Simple_Rest_Api.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simple_Rest_Api.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerResponse>> GetCustomersAsync();

        Task<CustomerResponse?> GetCustomerAsync(int id);

        Task<CustomerResponse> CreateCustomerAsync(CustomerRequest customer);

        Task UpdateCustomerAsync(CustomerRequest customer);

        Task DeleteCustomerAsync(int id);
    }
}
