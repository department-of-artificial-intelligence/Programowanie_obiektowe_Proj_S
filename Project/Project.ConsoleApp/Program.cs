using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Project.ConsoleApp;
using Project.DAL;
using Project.Models.Products;
using Project.Services.Abstractions;
using Project.Services.Abstractions.Orders;
using Project.Services.Abstractions.Person;
using Project.Services.Abstractions.Pizzeria;
using Project.Services.Abstractions.Products;
using Project.Services.Implementations;
using Project.Services.Implementations.Orders;
using Project.Services.Implementations.Person;
using Project.Services.Implementations.Pizzeria;
using Project.Services.Implementations.Products;
using static System.Runtime.InteropServices.JavaScript.JSType;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<PizzeriaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IIngredientService, IngredientService>();
builder.Services.AddScoped<IStandardPizzaService, StandardPizzaService>();
builder.Services.AddScoped<ICustomizedPizzaService, CustomizedPizzaService>();
builder.Services.AddScoped<IDrinkService, DrinkService>();

builder.Services.AddScoped<IContactInfoService, ContactInfoService>();
builder.Services.AddScoped<IManagerService, ManagerService>();
builder.Services.AddScoped<ICashierService, CashierService>();
builder.Services.AddScoped<IWaiterService, WaiterService>();
builder.Services.AddScoped<ICookService, CookService>();
builder.Services.AddScoped<IGuestCustomerService, GuestCustomerService>();
builder.Services.AddScoped<IOnlineCustomerService, OnlineCustomerService>();

builder.Services.AddScoped<IOrderItemService, OrderItemService>();
builder.Services.AddScoped<ILocalOrderService, LocalOrderService>();
builder.Services.AddScoped<IOnlineOrderService, OnlineOrderService>();

builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<IBranchService, BranchService>();
builder.Services.AddScoped<IPizzaChainService, PizzaChainService>();

builder.Services.AddScoped<IStatisticsService, StatisticsService>();

//--------------------------------------------------------------------

var app = builder.Build();

using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;

var context = services.GetRequiredService<PizzeriaDbContext>();
context.Database.EnsureDeleted();
context.Database.Migrate();

SeedData.Seed(services, context);

context.ChangeTracker.Clear();

var chain = context.PizzaChains
    .Include(c => c.Ingredients)
    .Include(c => c.Products).ThenInclude(p => ((Pizza)p).Ingredients)
    .Include(c => c.Branches).ThenInclude(b => b.Manager)
    .Include(c => c.Branches).ThenInclude(b => b.Employees)
    .Include(c => c.Branches).ThenInclude(b => b.Orders).ThenInclude(o => o.Items).ThenInclude(i => i.Product)
    .AsSplitQuery()
    .First();




Console.WriteLine("===== 8.Statystyki(dane wczytane z bazy) =====");

var statisticsService = services.GetRequiredService<IStatisticsService>();

Console.WriteLine($"=== Statystyki sieci {chain.Name} ===");
Console.WriteLine();
Console.WriteLine($"Liczba zamowien: {statisticsService.GetOrdersCount(chain)}");
Console.WriteLine($"Laczny przychod: {statisticsService.GetTotalRevenue(chain)} zl");
Console.WriteLine($"Srednia wartosc zamowienia: {statisticsService.GetAverageOrderValue(chain)} zl");

var mostExpensive = statisticsService.GetMostExpensiveProduct(chain);
if (mostExpensive != null)
    Console.WriteLine($"Najdrozszy produkt: {mostExpensive.Name} - {mostExpensive.Price} zl");

Console.WriteLine();
Console.WriteLine("Pracownicy ze stazem min. 5 lat:");
foreach (var e in statisticsService.GetEmployeesWithMinYears(chain, 5))
    Console.WriteLine($"  {e.FullName} ({e.Position}) - {e.YearsOfService} lat, pensja {e.Salary} zl");

Console.WriteLine();
Console.WriteLine("Przychod na oddzial:");
foreach (var b in statisticsService.GetRevenuePerBranch(chain))
    Console.WriteLine($"  {b.BranchAddress}: {b.OrdersCount} zamowien, {b.Revenue} zl");

Console.WriteLine();
Console.WriteLine("Zamowienia wedlug statusu:");
foreach (var s in statisticsService.GetOrdersCountByStatus(chain))
    Console.WriteLine($"  {s.Status}: {s.Count}");

Console.WriteLine();
Console.WriteLine("Srednia pensja wedlug stanowiska:");
foreach (var p in statisticsService.GetAverageSalaryByPosition(chain))
    Console.WriteLine($"  {p.Position}: {p.EmployeesCount} os., srednio {p.AverageSalary} zl");

Console.WriteLine();
Console.WriteLine("Top 3 produkty:");
foreach (var p in statisticsService.GetTopProducts(chain, 3))
    Console.WriteLine($"  {p.ProductName}: {p.QuantitySold} szt., {p.Revenue} zl");

Console.WriteLine();
Console.WriteLine("Skladniki wedlug kategorii:");
foreach (var c in statisticsService.GetIngredientsByCategory(chain))
    Console.WriteLine($"  {c.Category} ({c.Count}): {string.Join(", ", c.Ingredients)}");

Console.WriteLine();
Console.WriteLine("Przychod wedlug typu zamowienia:");
foreach (var t in statisticsService.GetRevenueByOrderType(chain))
    Console.WriteLine($"  {t.OrderType}: {t.OrdersCount} zamowien, {t.Revenue} zl");