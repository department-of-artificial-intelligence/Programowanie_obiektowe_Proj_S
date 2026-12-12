using CinemaNetworkManagement.Dal;
using CinemaNetworkManagement.Logic;
using CinemaNetworkManagement.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CinemaNetworkManagement.ConsoleApp.Database;

internal static class DatabaseSetup
{
    public static IHostBuilder CreateHostBuilder(string[] args)
    {
        return Host.CreateDefaultBuilder(args)
            .UseContentRoot(AppContext.BaseDirectory)
            .ConfigureLogging(logging => logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning))
            .ConfigureServices((host, services) =>
            {
                string connection = host.Configuration
                    .GetConnectionString("DefaultConnection")
                    ?? throw new InvalidOperationException("Brak DefaultConnection.");

                services.AddDbContext<CinemaDbContext>(options => options
                    .UseSqlServer(connection)
                    .UseSeeding((context, _) => Seed((CinemaDbContext)context)));
                services.AddScoped<CinemaNetwork>();
                services.AddScoped<IEmployeeManager, EmployeeManager>();
                services.AddScoped<ITicketManager, TicketManager>();
                services.AddScoped<ConsoleMenu>();
            });
    }

    private static void Seed(CinemaDbContext db)
    {
        if (db.Cinemas.Any())
            return;

        DateTime today = DateTime.Today;
        Movie movie = new Movie(1, "Przykladowy film", 1000m);

        Cinema first = new Cinema(1, "Kino Namietnosci", "Czestochowa", "Kinowa 10, 42-200");
        ScreeningRoom firstRoom = new ScreeningRoom(1, "Sala 1", first, 3, 5);
        first.AddRoom(firstRoom);

        Cinema second = new Cinema(2, "Kino Chwila Zapomnienia", "Czestochowa", "Aleja Armii Krajowej 5");
        ScreeningRoom secondRoom = new ScreeningRoom(2, "Sala 1", second, 2, 4);
        second.AddRoom(secondRoom);

        Employee employee = new Employee(1, "Jan", "Pijany");
        employee.AddEmployment(new Employment(1, employee, first, "Kasjer", 5000m, today));

        db.Cinemas.AddRange(first, second);
        db.Movies.Add(movie);
        db.Employees.Add(employee);
        db.SaveChanges();
    }
}
