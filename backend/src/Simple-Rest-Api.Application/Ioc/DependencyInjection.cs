using Microsoft.Extensions.DependencyInjection;
using Simple_Rest_Api.Application.Interfaces;
using Simple_Rest_Api.Application.Services;


namespace Simple_Rest_Api.Application.Ioc
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {

            services.AddScoped<ICustomerService, CustomerService>();

            return services;
        }
    }
}
