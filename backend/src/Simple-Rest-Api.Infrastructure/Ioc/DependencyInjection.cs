using Microsoft.Extensions.DependencyInjection;
using Simple_Rest_Api.Application.Interfaces;
using Simple_Rest_Api.Application.Services;
using Simple_Rest_Api.Infrastructure.Repositories;

namespace Simple_Rest_Api.Infrastructure.Ioc
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {

            services.AddScoped<ICustomerRepository, CustomerRepository>();

            return services;
        }
    }
}
