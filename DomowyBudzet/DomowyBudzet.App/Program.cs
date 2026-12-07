using DomowyBudzet.App;
using DomowyBudzet.Model.DataModels;
using DomowyBudzet.Service.Implementations;
using DomowyBudzet.Service.Abstractions;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddSingleton<IBudgetManager, BudgetManager>();
services.AddTransient<IBudgetStatistics, BudgetStatistics>();
services.AddTransient<MainConsoleView>();

var serviceProvider = services.BuildServiceProvider();

var mainConsoleView = serviceProvider.GetRequiredService<MainConsoleView>();
mainConsoleView.RunMenu();
