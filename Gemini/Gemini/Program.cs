
using Gemini.DAL;
using Gemini.dataModel;
using Gemini.Services;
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
            using IHost host = Host.CreateDefaultBuilder()
                .ConfigureLogging(logging =>
                {
                    logging.ClearProviders();
                    logging.AddConsole();
                })
                .ConfigureServices((context, services) =>
                {
                    var cns = context.Configuration
                        .GetConnectionString("DefaultConnection");

                    services.AddDbContext<PharmacyDbContext>(
                        options => options.UseSqlServer(cns));

                    services.AddTransient<IPharmacyStatisticsService,
                        PharmacyStatisticsService>();
                }).Build();

            using var scope = host.Services.CreateScope();

            var db = scope.ServiceProvider
                .GetRequiredService<PharmacyDbContext>();

            db.Database.Migrate();
            DatabaseSeeder.SeedDatabase(db);

            while (true)
            {
                Console.Clear();
                ShowMenu();

                string option = Console.ReadLine();

                if (option == "0")
                    break;

                using var operationScope = host.Services.CreateScope();

                var context = operationScope.ServiceProvider
                    .GetRequiredService<PharmacyDbContext>();

                var statsService = operationScope.ServiceProvider
                    .GetRequiredService<IPharmacyStatisticsService>();

                try
                {
                    switch (option)
                    {
                        case "1":
                            ShowPharmacies(context);
                            break;

                        case "2":
                            AddPharmacy(context);
                            break;

                        case "3":
                            EditPharmacy(context);
                            break;

                        case "4":
                            DeletePharmacy(context);
                            break;

                        case "5":
                            ShowMedicines(context);
                            break;

                        case "6":
                            AddMedicine(context);
                            break;

                        case "7":
                            EditMedicine(context);
                            break;

                        case "8":
                            DeleteMedicine(context);
                            break;

                        case "9":
                            ShowCategories(context);
                            break;

                        case "10":
                            AddCategory(context);
                            break;

                        case "11":
                            ShowInventory(context);
                            break;

                        case "12":
                            AddInventory(context);
                            break;

                        case "13":
                            EditInventory(context);
                            break;

                        case "14":
                            DeleteInventory(context);
                            break;

                        case "15":
                            ShowMedicinesByCategory(context, statsService);
                            break;

                        case "16":
                            ShowPrescriptionMedicines(statsService);
                            break;

                        case "17":
                            ShowAveragePrice(statsService);
                            break;

                        case "18":
                            ShowLowStockItems(statsService);
                            break;

                        case "19":
                            ShowTotalSales(statsService);
                            break;

                        case "20":
                            ShowMedicineCount(statsService);
                            break;

                        case "21":
                            ShowTopSellingMedicines(statsService);
                            break;

                        default:
                            Console.WriteLine("Nieprawidłowa opcja!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Błąd: {ex.Message}");
                }

                Console.WriteLine("\nNaciśnij dowolny klawisz...");
                Console.ReadKey();
            }
        }

        private static void ShowMenu()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("       SYSTEM APTEK GEMINI");
            Console.WriteLine("========================================");

            Console.WriteLine("\nAPTEKI");
            Console.WriteLine("1. Wyświetl apteki");
            Console.WriteLine("2. Dodaj aptekę");
            Console.WriteLine("3. Edytuj aptekę");
            Console.WriteLine("4. Usuń aptekę");

            Console.WriteLine("\nLEKI");
            Console.WriteLine("5. Wyświetl leki");
            Console.WriteLine("6. Dodaj lek");
            Console.WriteLine("7. Edytuj lek");
            Console.WriteLine("8. Usuń lek");

            Console.WriteLine("\nKATEGORIE");
            Console.WriteLine("9. Wyświetl kategorie");
            Console.WriteLine("10. Dodaj kategorię");

            Console.WriteLine("\nMAGAZYN");
            Console.WriteLine("11. Wyświetl stan magazynowy");
            Console.WriteLine("12. Dodaj lek do magazynu");
            Console.WriteLine("13. Zmień ilość leku");
            Console.WriteLine("14. Usuń pozycję z magazynu");

            Console.WriteLine("\nSTATYSTYKI");
            Console.WriteLine("15. Leki według kategorii");
            Console.WriteLine("16. Leki na receptę");
            Console.WriteLine("17. Średnia cena leków");
            Console.WriteLine("18. Niski stan magazynowy");
            Console.WriteLine("19. Łączna sprzedaż według aptek");
            Console.WriteLine("20. Liczba leków według kategorii");
            Console.WriteLine("21. Najlepiej sprzedające się leki");

            Console.WriteLine("\n0. Zakończ program");
            Console.WriteLine("========================================");
            Console.Write("Wybierz opcję: ");
        }

        private static void ShowPharmacies(PharmacyDbContext db)
        {
            foreach (var p in db.Pharmacies.ToList())
            {
                Console.WriteLine(
                    $"{p.Id}. {p.Name} | {p.City} | " +
                    $"{p.Address} | {p.PostalCode} | {p.Phone}");
            }
        }

        private static void AddPharmacy(PharmacyDbContext db)
        {
            var pharmacy = new Pharmacy();

            Console.Write("Nazwa: ");
            pharmacy.Name = Console.ReadLine();

            Console.Write("Miasto: ");
            pharmacy.City = Console.ReadLine();

            Console.Write("Adres: ");
            pharmacy.Address = Console.ReadLine();

            Console.Write("Kod pocztowy: ");
            pharmacy.PostalCode = Console.ReadLine();

            Console.Write("Telefon: ");
            pharmacy.Phone = Console.ReadLine();

            db.Pharmacies.Add(pharmacy);
            db.SaveChanges();

            Console.WriteLine("Dodano aptekę!");
        }

        private static void EditPharmacy(PharmacyDbContext db)
        {
            ShowPharmacies(db);

            Console.Write("ID apteki: ");
            int id = int.Parse(Console.ReadLine());

            var pharmacy = db.Pharmacies.Find(id);

            if (pharmacy == null)
            {
                Console.WriteLine("Nie znaleziono apteki.");
                return;
            }

            Console.Write("Nowa nazwa: ");
            pharmacy.Name = Console.ReadLine();

            Console.Write("Nowe miasto: ");
            pharmacy.City = Console.ReadLine();

            Console.Write("Nowy adres: ");
            pharmacy.Address = Console.ReadLine();

            Console.Write("Nowy kod pocztowy: ");
            pharmacy.PostalCode = Console.ReadLine();

            Console.Write("Nowy telefon: ");
            pharmacy.Phone = Console.ReadLine();

            db.SaveChanges();

            Console.WriteLine("Zaktualizowano aptekę!");
        }

        private static void DeletePharmacy(PharmacyDbContext db)
        {
            ShowPharmacies(db);

            Console.Write("ID apteki: ");
            int id = int.Parse(Console.ReadLine());

            var pharmacy = db.Pharmacies.Find(id);

            if (pharmacy == null)
            {
                Console.WriteLine("Nie znaleziono apteki.");
                return;
            }

            db.Pharmacies.Remove(pharmacy);
            db.SaveChanges();

            Console.WriteLine("Usunięto aptekę!");
        }

        private static void ShowMedicines(PharmacyDbContext db)
        {
            foreach (var m in db.Medicines.Include(m => m.Category))
            {
                Console.WriteLine(
                    $"{m.Id}. {m.Name} | {m.Price:F2} PLN | " +
                    $"{m.Category?.Name} | " +
                    $"Recepta: {(m.RequiresPrescription ? "Tak" : "Nie")}");
            }
        }

        private static void AddMedicine(PharmacyDbContext db)
        {
            var medicine = new Medicine();

            Console.Write("Nazwa leku: ");
            medicine.Name = Console.ReadLine();

            Console.Write("Cena: ");
            medicine.Price = decimal.Parse(Console.ReadLine());

            Console.Write("Kod kreskowy: ");
            medicine.Barcode = Console.ReadLine();

            Console.Write("Czy wymaga recepty? (t/n): ");
            medicine.RequiresPrescription = Console.ReadLine() == "t";

            ShowCategories(db);

            Console.Write("ID kategorii: ");
            int categoryId = int.Parse(Console.ReadLine());

            var category = db.Categories.Find(categoryId);

            if (category == null)
            {
                Console.WriteLine("Nie znaleziono kategorii.");
                return;
            }

            medicine.Category = category;

            db.Medicines.Add(medicine);
            db.SaveChanges();

            Console.WriteLine("Dodano lek!");
        }

        private static void EditMedicine(PharmacyDbContext db)
        {
            ShowMedicines(db);

            Console.Write("ID leku: ");
            int id = int.Parse(Console.ReadLine());

            var medicine = db.Medicines.Find(id);

            if (medicine == null)
            {
                Console.WriteLine("Nie znaleziono leku.");
                return;
            }

            Console.Write("Nowa nazwa: ");
            medicine.Name = Console.ReadLine();

            Console.Write("Nowa cena: ");
            medicine.Price = decimal.Parse(Console.ReadLine());

            Console.Write("Nowy kod kreskowy: ");
            medicine.Barcode = Console.ReadLine();

            Console.Write("Czy wymaga recepty? (t/n): ");
            medicine.RequiresPrescription = Console.ReadLine() == "t";

            ShowCategories(db);

            Console.Write("ID kategorii: ");
            int categoryId = int.Parse(Console.ReadLine());

            var category = db.Categories.Find(categoryId);

            if (category == null)
            {
                Console.WriteLine("Nie znaleziono kategorii.");
                return;
            }

            medicine.Category = category;

            db.SaveChanges();

            Console.WriteLine("Zaktualizowano lek!");
        }

        private static void DeleteMedicine(PharmacyDbContext db)
        {
            ShowMedicines(db);

            Console.Write("ID leku: ");
            int id = int.Parse(Console.ReadLine());

            var medicine = db.Medicines.Find(id);

            if (medicine == null)
            {
                Console.WriteLine("Nie znaleziono leku.");
                return;
            }

            db.Medicines.Remove(medicine);
            db.SaveChanges();

            Console.WriteLine("Usunięto lek!");
        }

        private static void ShowCategories(PharmacyDbContext db)
        {
            foreach (var c in db.Categories.ToList())
            {
                Console.WriteLine($"{c.Id}. {c.Name}");
            }
        }

        private static void AddCategory(PharmacyDbContext db)
        {
            Console.Write("Nazwa kategorii: ");

            var category = new Category
            {
                Name = Console.ReadLine()
            };

            db.Categories.Add(category);
            db.SaveChanges();

            Console.WriteLine("Dodano kategorię!");
        }

        private static List<PharmacyInventory> ShowInventory(
            PharmacyDbContext db)
        {
            var items = db.PharmacyInventories
                .Include(i => i.Pharmacy)
                .Include(i => i.Medicine)
                .ToList();

            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];

                Console.WriteLine(
                    $"{i + 1}. {item.Pharmacy.Name} | " +
                    $"{item.Medicine.Name} | " +
                    $"Ilość: {item.Quantity} | " +
                    $"Ważność: {item.ExpiryDate:dd.MM.yyyy} | " +
                    $"Partia: {item.BatchNumber}");
            }

            return items;
        }

        private static void AddInventory(PharmacyDbContext db)
        {
            ShowPharmacies(db);

            Console.Write("ID apteki: ");
            int pharmacyId = int.Parse(Console.ReadLine());

            ShowMedicines(db);

            Console.Write("ID leku: ");
            int medicineId = int.Parse(Console.ReadLine());

            var pharmacy = db.Pharmacies.Find(pharmacyId);
            var medicine = db.Medicines.Find(medicineId);

            if (pharmacy == null || medicine == null)
            {
                Console.WriteLine("Nie znaleziono apteki lub leku.");
                return;
            }

            Console.Write("Ilość: ");
            int quantity = int.Parse(Console.ReadLine());

            if (quantity < 0)
            {
                Console.WriteLine("Nieprawidłowa ilość.");
                return;
            }

            Console.Write("Data ważności (rrrr-mm-dd): ");
            DateTime expiryDate = DateTime.Parse(Console.ReadLine());

            Console.Write("Numer partii: ");
            string batchNumber = Console.ReadLine();

            var inventory = new PharmacyInventory
            {
                PharmacyId = pharmacyId,
                MedicineId = medicineId,
                Quantity = quantity,
                ExpiryDate = expiryDate,
                BatchNumber = batchNumber
            };

            db.PharmacyInventories.Add(inventory);
            db.SaveChanges();

            Console.WriteLine("Dodano lek do magazynu!");
        }

        private static void EditInventory(PharmacyDbContext db)
        {
            var items = ShowInventory(db);

            Console.Write("Numer pozycji: ");
            int index = int.Parse(Console.ReadLine()) - 1;

            if (index < 0 || index >= items.Count)
            {
                Console.WriteLine("Nieprawidłowa pozycja.");
                return;
            }

            Console.Write("Nowa ilość: ");
            int quantity = int.Parse(Console.ReadLine());

            if (quantity < 0)
            {
                Console.WriteLine("Nieprawidłowa ilość.");
                return;
            }

            items[index].Quantity = quantity;
            db.SaveChanges();

            Console.WriteLine("Zaktualizowano stan magazynowy!");
        }

        private static void DeleteInventory(PharmacyDbContext db)
        {
            var items = ShowInventory(db);

            Console.Write("Numer pozycji: ");
            int index = int.Parse(Console.ReadLine()) - 1;

            if (index < 0 || index >= items.Count)
            {
                Console.WriteLine("Nieprawidłowa pozycja.");
                return;
            }

            db.PharmacyInventories.Remove(items[index]);
            db.SaveChanges();

            Console.WriteLine("Usunięto pozycję z magazynu!");
        }

        private static void ShowMedicinesByCategory(
            PharmacyDbContext db,
            IPharmacyStatisticsService service)
        {
            ShowCategories(db);

            Console.Write("ID kategorii: ");
            int categoryId = int.Parse(Console.ReadLine());

            var medicines = service.GetMedicinesByCategory(categoryId);

            foreach (var m in medicines)
            {
                Console.WriteLine(
                    $"{m.Id}. {m.Name} | {m.Price:F2} PLN");
            }
        }

        private static void ShowPrescriptionMedicines(
            IPharmacyStatisticsService service)
        {
            var medicines = service.GetPrescriptionMedicines();

            foreach (var m in medicines)
            {
                Console.WriteLine(
                    $"{m.Id}. {m.Name} | {m.Price:F2} PLN");
            }
        }

        private static void ShowAveragePrice(
            IPharmacyStatisticsService service)
        {
            decimal average = service.GetAverageMedicinePrice();

            Console.WriteLine($"Średnia cena leków: {average:F2} PLN");
        }

        private static void ShowLowStockItems(
            IPharmacyStatisticsService service)
        {
            Console.Write("Minimalna ilość: ");
            int threshold = int.Parse(Console.ReadLine());

            var items = service.GetLowStockItems(threshold);

            foreach (var item in items)
            {
                Console.WriteLine(
                    $"{item.Pharmacy.Name} | " +
                    $"{item.Medicine.Name} | " +
                    $"Ilość: {item.Quantity}");
            }
        }

        private static void ShowTotalSales(
            IPharmacyStatisticsService service)
        {
            var sales = service.GetTotalSalesByPharmacy();

            if (sales.Count == 0)
            {
                Console.WriteLine("Brak danych o sprzedaży.");
                return;
            }

            foreach (var sale in sales)
            {
                Console.WriteLine($"{sale.Key}: {sale.Value:F2} PLN");
            }
        }

        private static void ShowMedicineCount(
            IPharmacyStatisticsService service)
        {
            var categories = service.GetMedicineCountByCategory();

            foreach (var category in categories)
            {
                Console.WriteLine(
                    $"{category.Key}: {category.Value} leków");
            }
        }

        private static void ShowTopSellingMedicines(
            IPharmacyStatisticsService service)
        {
            var medicines = service.GetTopSellingMedicines();

            if (medicines.Count == 0)
            {
                Console.WriteLine("Brak danych o sprzedaży.");
                return;
            }

            foreach (var m in medicines)
            {
                Console.WriteLine(
                    $"{m.MedicineName} | " +
                    $"Sprzedano: {m.TotalQuantitySold} | " +
                    $"Przychód: {m.TotalRevenue:F2} PLN");
            }
        }
    }
}
