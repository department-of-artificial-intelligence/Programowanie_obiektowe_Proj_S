using CinemaNetworkManagement.Dal;
using CinemaNetworkManagement.Model;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CinemaNetworkManagement.ConsoleApp.Database;

internal static class CinemaSaveAndLoadCheck
{
    public static void Run()
    {
        using IHost host = DatabaseSetup.CreateHostBuilder(Array.Empty<string>()).Build();
        using IServiceScope scope = host.Services.CreateScope();
        CinemaDbContext db = scope.ServiceProvider.GetRequiredService<CinemaDbContext>();

        if (!db.Cinemas.Any())
        {
            Cinema cinema = new Cinema(1, "Kino Centrum", "Czestochowa", "Kinowa 1");
            db.Cinemas.Add(cinema);
            db.SaveChanges();
            Console.WriteLine("Zapisano kino do bazy.");
        }

        foreach (Cinema cinema in db.Cinemas.OrderBy(cinema => cinema.Id))
        {
            Console.WriteLine($"Odczytano: {cinema.Id} | {cinema.Name} | {cinema.City}");
        }
    }
}
