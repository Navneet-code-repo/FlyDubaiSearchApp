using FlyDubaiSearchApp.Application.Interfaces;
using FlyDubaiSearchApp.Infrastructure.Repositories;
using FlyDubaiSearchApp.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FlyDubaiSearchApp.Infrastructure.Extensions
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            // Register token service for JWT generation
            services.AddScoped<IJwtService, JwtService>();

            // Register repository or other infrastructure services
            services.AddScoped<IUserRepository, UserRepository>();

            services.AddScoped<IReservationRepository, ReservationRepository>();

            return services;
        }
    }
}
