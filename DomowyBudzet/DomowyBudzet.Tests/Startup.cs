using DomowyBudzet.Service.Abstractions;
using DomowyBudzet.Service.Implementations;
using Microsoft.Extensions.DependencyInjection;
using DomowyBudzet.DAL;
using Microsoft.EntityFrameworkCore;

namespace DomowyBudzet.Tests;

public class Startup {
    public void ConfigureServices(IServiceCollection services) {
        services.AddEntityFrameworkInMemoryDatabase().AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("InMemoryDb"));

        services.AddScoped<IBudgetManager, BudgetManager>();
        services.AddScoped<IBudgetStatistics, BudgetStatistics>();
        services.SeedData();
    }
}
