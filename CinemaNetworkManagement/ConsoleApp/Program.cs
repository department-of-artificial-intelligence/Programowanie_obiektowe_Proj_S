using CinemaNetworkManagement.ConsoleApp.Database;
using CinemaNetworkManagement.Dal;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CinemaNetworkManagement.ConsoleApp;

internal class Program
{
    public static IHostBuilder CreateHostBuilder(string[] args) => DatabaseSetup.CreateHostBuilder(args);

    private static int Main(string[] args)
    {
        try
        {
            using IHost host = CreateHostBuilder(args).Build();
            using IServiceScope scope = host.Services.CreateScope();
            CinemaDbContext db = scope.ServiceProvider.GetRequiredService<CinemaDbContext>();
            db.Database.Migrate();

            scope.ServiceProvider.GetRequiredService<ConsoleMenu>().Run();
            return 0;
        }
        catch (DbUpdateException)
        {
            Console.Error.WriteLine("Nie udalo sie zapisac danych. Uruchom program ponownie i sprawdz stan w bazie.");
            return 1;
        }
        catch (SqlException)
        {
            Console.Error.WriteLine(@"Blad SQL Server. Sprawdz, czy (localdb)\MSSQLLocalDB jest dostepny i czy ustawienia polaczenia sa poprawne.");
            return 1;
        }
    }
}
