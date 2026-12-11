using CinemaNetworkManagement.ConsoleApp.Database;
using Microsoft.Extensions.Hosting;

internal partial class Program
{
    public static IHostBuilder CreateHostBuilder(string[] args)
    {
        return DatabaseSetup.CreateHostBuilder(args);
    }
}
