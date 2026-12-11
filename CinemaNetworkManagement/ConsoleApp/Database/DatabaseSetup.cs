using CinemaNetworkManagement.Dal;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CinemaNetworkManagement.ConsoleApp.Database;

internal static class DatabaseSetup
{
    public static IHostBuilder CreateHostBuilder(string[] args)
    {
        return Host.CreateDefaultBuilder(args)
            .UseContentRoot(AppContext.BaseDirectory)
            .ConfigureServices((host, services) =>
            {
                string connection = host.Configuration
                    .GetConnectionString("DefaultConnection")
                    ?? throw new InvalidOperationException("Brak DefaultConnection.");

                services.AddDbContext<CinemaDbContext>(options =>
                    options.UseSqlServer(connection));
            });
    }
}
