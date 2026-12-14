using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Yoma_ECommerce.Application.IRepositories;
using Yoma_ECommerce.Infrastructure.Repositories;

namespace Yoma_ECommerce.Infrastructure.Persistence
{
    public static class DbConfiguration
    {
        public static IServiceCollection ConfigSqlServer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IProductRepository, ProductRepository>();

            return services;
        }
    }
}
