using DomowyBudzet.Service.Abstractions;
using DomowyBudzet.Service.Implementations;
using Microsoft.Extensions.DependencyInjection;

namespace DomowyBudzet.Tests;

public class Startup {
    public void ConfigureServices(IServiceCollection services) {
        services.AddScoped<IBudgetManager, BudgetManager>();
        services.AddTransient<IBudgetStatistics, BudgetStatistics>();
    }
}
