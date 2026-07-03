using Microsoft.EntityFrameworkCore;
using Simple_Rest_Api.Domain.Entities;


namespace Simple_Rest_Api.Infrastructure.Repositories
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();
    }
}
