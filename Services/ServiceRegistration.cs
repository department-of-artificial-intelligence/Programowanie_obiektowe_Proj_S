using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Model;
using Services.Interfaces;
using Services.Services;

namespace Services
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddFilmServices(this IServiceCollection services)
        {
            services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IMovieService, MovieService>();
            services.AddScoped<IRentalService, RentalService>();
            services.AddScoped<IForumService, ForumService>();
            return services;
        }
    }
}
