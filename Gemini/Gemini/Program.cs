using Gemini.DAL;
using Gemini.dataModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;

namespace Gemini
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);

            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();

            string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Nie znaleziono DefaultConnection w appsettings.json!");

            builder.Services.AddDbContext<PharmacyDbContext>(options =>
                options.UseSqlServer(connectionString));

            var host = builder.Build();

            using (var scope = host.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<PharmacyDbContext>();

                dbContext.Database.Migrate();

                SeedDatabase(dbContext);
            }

            Console.WriteLine("==================================================");
            Console.WriteLine("  POŁĄCZENIE Z BAZĄ SQL SERVER ZAKOŃCZONE SUKCESEM!");
            Console.WriteLine("==================================================");
        }

        private static void SeedDatabase(PharmacyDbContext db)
        {
            if (!db.Pharmacies.Any())
            {
                var p1 = new Pharmacy { Name = "Apteka Gemini Centrum", City = "Częstochowa", Address = "Wolności 10", PostalCode = "42-200", Phone = "123456789" };
                var p2 = new Pharmacy { Name = "Apteka Gemini Północ", City = "Częstochowa", Address = "Armii Krajowej 15", PostalCode = "42-201", Phone = "987654321" };
                db.Pharmacies.AddRange(p1, p2);

                var cat1 = new Category { Name = "Przeciwbólowe" };
                var cat2 = new Category { Name = "Antybiotyki" };
                db.Categories.AddRange(cat1, cat2);

                var m1 = new Medicine { Name = "Apap 500mg", Price = 14.99m, Category = cat1, RequiresPrescription = false, Barcode = "5900000001" };
                var m2 = new Medicine { Name = "Amotaks 1g", Price = 35.00m, Category = cat2, RequiresPrescription = true, Barcode = "5900000002" };
                db.Medicines.AddRange(m1, m2);

                db.SaveChanges();

                db.PharmacyInventories.AddRange(
                    new PharmacyInventory { PharmacyId = p1.Id, MedicineId = m1.Id, Quantity = 50, ExpiryDate = DateTime.Now.AddMonths(12), BatchNumber = "B001" },
                    new PharmacyInventory { PharmacyId = p1.Id, MedicineId = m2.Id, Quantity = 5, ExpiryDate = DateTime.Now.AddMonths(3), BatchNumber = "B002" }
                );

                db.SaveChanges();
                Console.WriteLine("Zaseedowano dane początkowe do bazy danych!");
            }
        }
    }
}