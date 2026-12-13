using Microsoft.Extensions.DependencyInjection;
using BudgetSystem.Logic;
using BudgetSystem.Logic.Interfaces;

namespace BudgetSystem.Tests;

public class Startup {
    public void ConfigureServices(IServiceCollection services) {
        services.AddTransient<ICurrencyService, CurrencyService>();
    }
}
