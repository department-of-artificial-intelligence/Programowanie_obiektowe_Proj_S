using Gemini.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Gemini.UI
{
    public class MainMenu
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly AppSession _session;

        public MainMenu(IServiceScopeFactory scopeFactory, AppSession session)
        {
            _scopeFactory = scopeFactory;
            _session = session;
        }

        public void Run()
        {
            InitializeSession();

            while (true)
            {
                Console.Clear();
                PrintOptions();

                string? option = Console.ReadLine();
                if (option == "0")
                    break;

                using var scope = _scopeFactory.CreateScope();
                var pharmacies = scope.ServiceProvider.GetRequiredService<PharmacyMenu>();
                var users = scope.ServiceProvider.GetRequiredService<UserMenu>();
                var medicines = scope.ServiceProvider.GetRequiredService<MedicineMenu>();
                var inventory = scope.ServiceProvider.GetRequiredService<InventoryMenu>();
                var stats = scope.ServiceProvider.GetRequiredService<StatisticsMenu>();
                var sales = scope.ServiceProvider.GetRequiredService<SaleMenu>();

                try
                {
                    switch (option)
                    {
                        case "1": pharmacies.ShowAll(); break;
                        case "2": pharmacies.Add(); break;
                        case "3": pharmacies.Edit(); break;
                        case "4": pharmacies.Delete(); break;
                        case "5": sales.SwitchActivePharmacy(); break;

                        case "6": users.ShowCashiers(); break;
                        case "7": users.AddCashier(); break;
                        case "8": users.EditCashier(); break;
                        case "9": users.DeleteCashier(); break;
                        case "10": users.SwitchActiveUser(); break;

                        case "11": medicines.ShowAll(); break;
                        case "12": medicines.Add(); break;
                        case "13": medicines.Edit(); break;
                        case "14": medicines.Delete(); break;
                        case "15": medicines.ShowCategories(); break;
                        case "16": medicines.AddCategory(); break;

                        case "17": inventory.ShowAll(); break;
                        case "18": inventory.Add(); break;
                        case "19": inventory.EditQuantity(); break;
                        case "20": inventory.Delete(); break;
                        case "21": sales.ProcessNewSale(); break;

                        case "22": stats.ShowMedicinesByCategory(); break;
                        case "23": stats.ShowPrescriptionMedicines(); break;
                        case "24": stats.ShowAveragePrice(); break;
                        case "25": stats.ShowLowStockItems(); break;
                        case "26": stats.ShowTotalSales(); break;
                        case "27": stats.ShowMedicineCount(); break;
                        case "28": stats.ShowTopSellingMedicines(); break;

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

        private void InitializeSession()
        {
            using var scope = _scopeFactory.CreateScope();
            var userService = scope.ServiceProvider.GetRequiredService<IUserService>();
            var pharmacyService = scope.ServiceProvider.GetRequiredService<IPharmacyService>();

            _session.CurrentUser = userService.GetOrCreateDefaultAdmin();
            _session.CurrentPharmacy = pharmacyService.GetAll().FirstOrDefault();
        }

        private void PrintOptions()
        {
            string pharmacyLabel = _session.CurrentPharmacy != null
                ? $"{_session.CurrentPharmacy.Name} ({_session.CurrentPharmacy.City})"
                : "Brak wybranej apteki";

            Console.WriteLine("==========================================================");
            Console.WriteLine("                  SYSTEM APTEK GEMINI");
            Console.WriteLine($"  Użytkownik: {_session.CurrentUser.Username} [{_session.CurrentUser.RoleName}]");
            Console.WriteLine($"  Apteka:     {pharmacyLabel}");
            Console.WriteLine("==========================================================");

            Console.WriteLine("\nZARZĄDZANIE APTEKĄ I PERSONELEM");
            Console.WriteLine("1.  Wyświetl apteki");
            Console.WriteLine("2.  Dodaj aptekę");
            Console.WriteLine("3.  Edytuj aptekę");
            Console.WriteLine("4.  Usuń aptekę");
            Console.WriteLine("5.  Zmień aktywną aptekę");
            Console.WriteLine("6.  Wyświetl kasjerów");
            Console.WriteLine("7.  Dodaj kasjera (Admin)");
            Console.WriteLine("8.  Edytuj kasjera (Admin)");
            Console.WriteLine("9.  Usuń kasjera (Admin)");
            Console.WriteLine("10. Zmień aktywnego użytkownika (Admin / Kasjer)");

            Console.WriteLine("\nLEKI I KATEGORIE");
            Console.WriteLine("11. Wyświetl leki");
            Console.WriteLine("12. Dodaj lek");
            Console.WriteLine("13. Edytuj lek");
            Console.WriteLine("14. Usuń lek");
            Console.WriteLine("15. Wyświetl kategorie");
            Console.WriteLine("16. Dodaj kategorię");

            Console.WriteLine("\nMAGAZYN I SPRZEDAŻ");
            Console.WriteLine("17. Wyświetl stan magazynowy");
            Console.WriteLine("18. Dodaj lek do magazynu");
            Console.WriteLine("19. Zmień ilość leku");
            Console.WriteLine("20. Usuń pozycję z magazynu");
            Console.WriteLine("21. Nowa sprzedaż (Kasa fiskalna)");

            Console.WriteLine("\nSTATYSTYKI");
            Console.WriteLine("22. Leki według kategorii");
            Console.WriteLine("23. Leki na receptę");
            Console.WriteLine("24. Średnia cena leków");
            Console.WriteLine("25. Niski stan magazynowy");
            Console.WriteLine("26. Łączna sprzedaż według aptek");
            Console.WriteLine("27. Liczba leków według kategorii");
            Console.WriteLine("28. Najlepiej sprzedające się leki");

            Console.WriteLine("\n0.  Zakończ program");
            Console.WriteLine("==========================================================");
            Console.Write("Wybierz opcję: ");
        }
    }
}