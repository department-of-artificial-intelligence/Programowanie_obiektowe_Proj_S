using DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ConsoleApp;
using Services;

// Settings come from appsettings.json (next to the program). The connection string is ConnectionStrings:DefaultConnection.
// Look at the data: Visual Studio > View > SQL Server Object Explorer > (localdb)\MSSQLLocalDB > Databases > ParkingDb.
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();
var connectionString = configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is missing in appsettings.json.");

var services = new ServiceCollection();
services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
services.AddScoped<IParkingLotService, ParkingLotService>();
services.AddScoped<IParkingSlotService, ParkingSlotService>();
services.AddScoped<ICustomerService, CustomerService>();
services.AddScoped<IReservationService, ReservationService>();
services.AddScoped<IPaymentService, PaymentService>();
services.AddScoped<Tui>();

using var provider = services.BuildServiceProvider();
using var scope = provider.CreateScope(); // one scope = one AppDbContext shared by all services

var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

// db.Database.EnsureDeleted();
//db.Database.EnsureCreated();

db.Database.Migrate();
if (!db.ParkingLots.Any())
    new DataSeeder().Seed(db); // sample data, only into an empty database

await scope.ServiceProvider.GetRequiredService<Tui>().Run();
