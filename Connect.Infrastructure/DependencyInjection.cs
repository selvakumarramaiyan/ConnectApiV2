using Connect.Application.Interfaces;
using Connect.Application.Interfaces.Services;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.Repositories;
using Connect.Infrastructure.Security;
using Connect.Infrastructure.Services;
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

            // Scrutor - Automatic Infrastructure Service Registration
            services.Scan(scan => scan
                .FromAssemblyOf<UserRepository>()
                .AddClasses(classes => classes
                    .Where(type =>
                        type.Name.EndsWith("Service") &&
                        !type.IsAbstract))
                .AsMatchingInterface()
                .WithScopedLifetime());

            // Security Registration
            services.AddScoped<IPasswordVerifier, PasswordVerifier>();

            // Jwt Token Service Registration
            services.AddSingleton<IJwtTokenService, JwtTokenService>();

            services.AddScoped<ICommunicationProvider,EmailCommunicationProviderService>();
            services.AddScoped<ICommunicationProvider, SmsCommunicationProviderService>();

            services.AddScoped<ICommunicationFactory,CommunicationFactoryService>();
            services.AddSingleton<ITemplateRenderer, TemplateRenderer>();
            services.AddScoped<IOtpService, OtpService>();
            services.AddScoped<IPhotoStorage, PhotoStorage>();
            services.AddScoped<IFileStorageService, FileStorageService>();

            //Geo Location
            services.AddHttpClient<IGeoLocationService, GeoLocationService>();
            // Unit Of Work Registration
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
