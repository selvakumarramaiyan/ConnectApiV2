using Connect.Application.Mappings;
using Connect.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Connect.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // AutoMapper Registration
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<UserProfile>();
                cfg.AddProfile<RoleTypeProfile>();
                cfg.AddProfile<ActivityProfile>();
                cfg.AddProfile<ClientProfile>();
                cfg.AddProfile<ProcessProfile>();
                cfg.AddProfile<CAPALogProfile>();
                cfg.AddProfile<MiscellaneousMasterProfile>();
                cfg.AddProfile<ClientProcessManagerProfile>();
                cfg.AddProfile<UserClientAssignProfile>();
                cfg.AddProfile<ProductionProfile>();
            });

            // Scrutor - Automatic Services Registration
            services.Scan(scan => scan
                .FromAssemblyOf<UserService>()
                .AddClasses(classes => classes
                    .Where(type => type.Name.EndsWith("Service")))
                .AsMatchingInterface()
                .WithScopedLifetime());

            return services;
        }
    }
}
