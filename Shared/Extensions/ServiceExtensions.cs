using Microsoft.Extensions.DependencyInjection;
using Shared.Database;
using Shared.Factory;
using Shared.Repository;

namespace Shared.Extensions;

public static class ServiceExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddRepositories()
        {
            services.AddTransient<IUserRepository, UserRepository>();
            services.AddTransient<IProductRepository, ProductRepository>();
            services.AddTransient<IOrderRepository, OrderRepository>();
            return services;
        }

        public IServiceCollection AddFactory()
        {
            services.AddSingleton<IDbConnectionFactory, PostgresConnectionFactory>();
            services.AddSingleton<IUnitOfWorkFactory, UnitOfWorkFactory>();
            return services;
        }
    }
}
