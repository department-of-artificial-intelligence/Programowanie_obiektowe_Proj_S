using System.Text;
using System.Data.Common;
using DAL;
using ForumFilmowe.Menus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Services;

namespace ForumFilmowe
{
    internal static class Program
    {
        private static async Task<int> Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
            {
                Args = args,
                ContentRootPath = AppContext.BaseDirectory
            });
            var connectionString = builder.Configuration.GetConnectionString("ForumFilmoweDb")
                ?? throw new InvalidOperationException("Brak konfiguracji ForumFilmoweDb.");
            builder.Logging.ClearProviders();
            builder.Services.AddDbContextFactory<AppDbContext>(options => options.UseSqlServer(connectionString));
            builder.Services.AddScoped<DataSeeder>();
            builder.Services.AddFilmServices();
            builder.Services.AddScoped<IUserInterface, ConsoleMenu>();

            using var host = builder.Build();
            try
            {
                await using (var startup = host.Services.CreateAsyncScope())
                {
                    var db = startup.ServiceProvider.GetRequiredService<AppDbContext>();
                    var pending = (await db.Database.GetPendingMigrationsAsync()).ToList();
                    if (pending.Count != 0)
                    {
                        Console.WriteLine($"Baza {db.Database.GetDbConnection().Database} • aktualizacje: {pending.Count}");
                        Console.WriteLine("Aktualizacja dodaje kolejkę i zastępuje pola IsActive i IsExpired obliczeniami z dat.");
                        Console.Write("Zastosować migracje? [t/N] ");
                        if (!string.Equals(Console.ReadLine()?.Trim(), "t", StringComparison.OrdinalIgnoreCase))
                        {
                            return 0;
                        }

                        await db.Database.MigrateAsync();
                    }

                    if (builder.Configuration.GetValue("SeedDemoData", true)
                        && !await db.Users.AnyAsync())
                    {
                        startup.ServiceProvider.GetRequiredService<DataSeeder>().Seed(db);
                    }

                    if (pending.Any(m => m.EndsWith("_RentalQueueAndAvailability"))
                        && builder.Configuration.GetValue("SeedDemoData", true))
                    {
                        await db.Movies.Where(m => m.Title == "Interstellar" && m.YearOfRelease == 2014
                            && m.TrailerUrl == "" && m.Producer == "Emma Thomas")
                        .ExecuteUpdateAsync(setters => setters.SetProperty(m => m.TrailerUrl,
                            "https://www.youtube.com/watch?v=zSWdZVtXT7E"));
                    }
                }

                await using var scope = host.Services.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<IUserInterface>().RunAsync();
                return 0;
            }
            catch (Exception ex) when (ex is DbException or DbUpdateException or InvalidOperationException)
            {
                Console.Error.WriteLine("Sprawdź instancję SQL Server, appsettings.json i stan migracji.");
                Console.Error.WriteLine(ex.GetBaseException().Message);
                return 1;
            }
        }
    }
}
