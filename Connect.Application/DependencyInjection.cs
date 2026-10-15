using Connect.Application.Interfaces.Services;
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
                cfg.AddProfile<ActivityProfile>();
            });

            // Services Registration
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ILoginHistoryService, LoginHistoryService>();
            services.AddScoped<IActivityService, ActivityService>();

            return services;
        }
    }
}
