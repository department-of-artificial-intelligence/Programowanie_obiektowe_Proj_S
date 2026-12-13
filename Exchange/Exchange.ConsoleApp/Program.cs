using Exchange.DAL;
using Exchange.Model.DataModels;
using Exchange.Services;
using Exchange.Services.Interfaces;
using Exchange.Services.Interfaces.Reports;
using Exchange.Services.Reports;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Exchange.DTO.Results;

namespace Exchange.ConsoleApp;

internal class Program
{
    static void Main()
    {
        //var (network, rates, customers, baseCurrency) = DataSeeder.Create();
        IHost _host = Host.CreateDefaultBuilder()
            .ConfigureLogging(logging => logging.SetMinimumLevel(LogLevel.Warning))
            .ConfigureServices((context, services) => {
                var cns = context.Configuration.GetConnectionString("DefaultConnection");

                services.AddDbContext<AppDbContext>(options => options.UseSqlServer(cns));

                services.AddScoped<IExchangeRateProvider, ExchangeRateService>();
                services.AddScoped<IExchangeRateManager, ExchangeRateService>();
                services.AddScoped<ICashRegisterService, CashRegisterService>();
                services.AddScoped<ITransactionService, TransactionService>();
                services.AddScoped<ITransactionHistory, TransactionService>();
                services.AddScoped<IStatisticsService, StatisticsService>();
                services.AddScoped<INetworkService, NetworkService>();
                services.AddScoped<IReportService, ReportService>();
                services.AddTransient<IReport, CurrencyReport>();
                services.AddTransient<IReport, EmployeeReport>();
                services.AddTransient<IReport, BranchReport>();
                services.AddTransient<IReport, DailyReport>();
                services.AddTransient<IReport, BranchCurrencyReport>();
            }).Build();

        using var scope = _host.Services.CreateScope();
        IServiceProvider services = scope.ServiceProvider;

        EmployeeDto currentEmployee;
        try {
            DataSeeder.Seed(services.GetRequiredService<AppDbContext>());

            var networkService = services.GetRequiredService<INetworkService>();
            currentEmployee = networkService.GetBranches().SelectMany(b => networkService.GetEmployees(b.Id)).FirstOrDefault()
                ?? throw new InvalidOperationException("Brak pracowników w bazie");
        } catch (Exception e) {
            Console.WriteLine($"Nie udało się uruchomić aplikacji z bazą danych: {e.Message}");
            return;
        }

        /*
        var services = new ServiceCollection();
        services.AddSingleton<AppDbContext>();
        services.AddTransient<IExchangeRateProvider, ExchangeRateService>();
        services.AddTransient<ICashRegisterService, CashRegisterService>();

        services.AddSingleton<TransactionService>();
        services.AddTransient<ITransactionService>(x => x.GetRequiredService<TransactionService>());
        services.AddTransient<ITransactionHistory>(x => x.GetRequiredService<TransactionService>());

        services.AddTransient<IStatisticsService, StatisticsService>();
        services.AddTransient<INetworkService, NetworkService>();
        services.AddTransient<IReportService, ReportService>();
        services.AddTransient<IReport, CurrencyReport>();
        services.AddTransient<IReport, EmployeeReport>();
        services.AddTransient<IReport, BranchReport>();
        services.AddTransient<IReport, DailyReport>();
        services.AddTransient<IReport, BranchCurrencyReport>();

        using ServiceProvider serviceProvider = services.BuildServiceProvider();

        Employee currentEmployee = serviceProvider.GetRequiredService<INetworkService>().GetEmployee(1);
        */
        ConsoleUI ui = new(
            services.GetRequiredService<ITransactionService>(),
            services.GetRequiredService<IStatisticsService>(),
            services.GetRequiredService<IReportService>(),
            services.GetRequiredService<INetworkService>(),
            currentEmployee);

        //IExchangeRateProvider rateProvider = new ExchangeRateService(rates);
        //ICashRegisterService cashRegisterService = new CashRegisterService();

        //var transactionService = new TransactionService(network.Branches, customers, serviceProvider.GetRequiredService<IExchangeRateProvider>(), serviceProvider.GetRequiredService<ICashRegisterService>(), baseCurrency);
        //IStatisticsService statisticsService = new StatisticsService(transactionService);

        /*
         IReportService reportService = new ReportService(transactionService, [
            new CurrencyReport(),
            new EmployeeReport(),
            new BranchReport(),
            new DailyReport(),
            new BranchCurrencyReport()
            ]);
        */

        //INetworkService networkService = new NetworkService(network);

        //Employee currentEmployee = networkService.GetEmployee(1);


        //ConsoleUI ui = new (transactionService, statisticsService, reportService, networkService, currentEmployee);
        ui.Run();
    }
}
