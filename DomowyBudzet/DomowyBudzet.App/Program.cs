using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using DomowyBudzet.DAL;
using DomowyBudzet.Model.DataModels;
using DomowyBudzet.Service.Abstractions;
using DomowyBudzet.Service.Implementations;
using DomowyBudzet.App;

IHost _host = Host.CreateDefaultBuilder().ConfigureServices((context, services) => {
    var cns = context.Configuration.GetConnectionString("DefaultConnection");
    services.AddDbContext<AppDbContext>(options => options.UseSqlServer(cns));
    services.AddScoped<IBudgetManager, BudgetManager>();
    services.AddScoped<IBudgetStatistics, BudgetStatistics>();
}).Build();

using (var scope = _host.Services.CreateScope()) {
    var provider = scope.ServiceProvider;
    var context = provider.GetService<AppDbContext>();
    if(context != null) {
        context.Database.Migrate();
        context.Database.EnsureCreated();

        if(!context.Categories.Any()) {
            var categories = Enum.GetValues<CategoryType>().Select(type => new Category { Type = type });

            context.Categories.AddRange(categories);
            context.SaveChanges();
        }
    }

    var budgetManager = provider.GetRequiredService<IBudgetManager>();
    var budgetStatistics = provider.GetRequiredService<IBudgetStatistics>();
    MainConsoleView mainConsoleView = new MainConsoleView(budgetManager, budgetStatistics);
    mainConsoleView.RunMenu();
}
