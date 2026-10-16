using Connect.Application.Interfaces;
using Connect.Application.Interfaces.Services;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.Repositories;
using Connect.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Connect.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // EF Core Registration
            services.AddDbContext<ConnectDBContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"));
            });

            // Dapper Registration
            services.AddSingleton<DapperContext>();

            // Scrutor - Automatic Repository Registration
            services.Scan(scan => scan
                .FromAssemblyOf<UserRepository>()
                .AddClasses(classes => classes
                    .Where(type => type.Name.EndsWith("Repository")))
                .AsMatchingInterface()
                .WithScopedLifetime());

            // Security Registration
            services.AddScoped<IPasswordVerifier, PasswordVerifier>();

            // Unit Of Work Registration
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
