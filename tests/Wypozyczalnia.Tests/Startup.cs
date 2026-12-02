using Microsoft.Extensions.DependencyInjection;
using Wypozyczalnia.Logic;
using Wypozyczalnia.Logic.Interfaces;

namespace Wypozyczalnia.Tests;

public class Startup {
    public void ConfigureServices(IServiceCollection services) {
        services.AddTransient<ICennikService, CennikService>();
    }
}
