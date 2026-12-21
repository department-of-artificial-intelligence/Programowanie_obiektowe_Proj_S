using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Project.DAL.Data;
using Project.Logic.Services;
using Project.UI.ConsoleApp.Common;
using Project.UI.ConsoleApp.Menus;

using IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureLogging(logging => logging.ClearProviders())
    .ConfigureServices((context, services) =>
    {
        string connectionString = context.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

        // Application services
        services.AddScoped<UserApplicationService>();
        services.AddScoped<WalletApplicationService>();
        services.AddScoped<CarApplicationService>();
        services.AddScoped<ChargingStationApplicationService>();
        services.AddScoped<ChargingSessionApplicationService>();

        // Console UI
        services.AddScoped<EntityPicker>();
        services.AddScoped<UsersMenu>();
        services.AddScoped<WalletsMenu>();
        services.AddScoped<CarsMenu>();
        services.AddScoped<StationsMenu>();
        services.AddScoped<SessionsMenu>();
        services.AddScoped<ReportsMenu>();
        services.AddScoped<MainMenu>();
    })
    .Build();

await using AsyncServiceScope scope = host.Services.CreateAsyncScope();

try
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Uncomment to drop the database
    //dbContext.Database.EnsureDeleted();

    await dbContext.Database.MigrateAsync();
}
catch (Exception ex)
{
    ConsoleOutput.Error($"Could not connect to or migrate the database: {ex.Message}");
    return;
}

await scope.ServiceProvider.GetRequiredService<MainMenu>().RunAsync();

Console.WriteLine("Goodbye!");
