using Gemini.DAL;
using Gemini.Services;
using Gemini.UI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Gemini
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using IHost host = Host.CreateDefaultBuilder(args)
                .ConfigureLogging(logging =>
                {
                    logging.ClearProviders();
                    //logging.AddConsole();
                })
                .ConfigureServices((context, services) =>
                {
                    var cns = context.Configuration.GetConnectionString("DefaultConnection");
                    services.AddDbContext<PharmacyDbContext>(options => options.UseSqlServer(cns));

                    services.AddSingleton<AppSession>();
                    services.AddScoped<IUserService, UserService>();
                    services.AddScoped<IPharmacyService, PharmacyService>();
                    services.AddScoped<IMedicineService, MedicineService>();
                    services.AddScoped<ICategoryService, CategoryService>();
                    services.AddScoped<IInventoryService, InventoryService>();
                    services.AddScoped<ISaleService, SaleService>();
                    services.AddScoped<IPharmacyStatisticsService, PharmacyStatisticsService>();

                    services.AddScoped<PharmacyMenu>();
                    services.AddScoped<UserMenu>();
                    services.AddScoped<MedicineMenu>();
                    services.AddScoped<InventoryMenu>();
                    services.AddScoped<SaleMenu>();
                    services.AddScoped<StatisticsMenu>();
                    services.AddSingleton<MainMenu>();
                })
                .Build();

            using (var scope = host.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<PharmacyDbContext>();
                db.Database.Migrate();
                DatabaseSeeder.SeedDatabase(db);
            }

            host.Services.GetRequiredService<MainMenu>().Run();
        }
    }
}