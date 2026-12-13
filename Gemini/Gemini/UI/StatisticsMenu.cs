using Gemini.Services;

namespace Gemini.UI
{
    public class StatisticsMenu
    {
        private readonly IPharmacyStatisticsService _statsService;
        private readonly MedicineMenu _medicineMenu;

        public StatisticsMenu(IPharmacyStatisticsService statsService, MedicineMenu medicineMenu)
        {
            _statsService = statsService;
            _medicineMenu = medicineMenu;
        }

        public void ShowMedicinesByCategory()
        {
            _medicineMenu.ShowCategories();
            int categoryId = ConsoleHelper.ReadInt("ID kategorii: ");

            foreach (var m in _statsService.GetMedicinesByCategory(categoryId))
            {
                Console.WriteLine($"{m.Id}. {m.Name} | {m.Price:F2} PLN");
            }
        }

        public void ShowPrescriptionMedicines()
        {
            foreach (var m in _statsService.GetPrescriptionMedicines())
            {
                Console.WriteLine($"{m.Id}. {m.Name} | {m.Price:F2} PLN");
            }
        }

        public void ShowAveragePrice()
        {
            decimal average = _statsService.GetAverageMedicinePrice();
            Console.WriteLine($"Średnia cena leków: {average:F2} PLN");
        }

        public void ShowLowStockItems()
        {
            int threshold = ConsoleHelper.ReadInt("Minimalna ilość: ");

            foreach (var item in _statsService.GetLowStockItems(threshold))
            {
                Console.WriteLine($"{item.PharmacyName} | {item.MedicineName} | Ilość: {item.Quantity}");
            }
        }

        public void ShowTotalSales()
        {
            var sales = _statsService.GetTotalSalesByPharmacy();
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

        public void ShowMedicineCount()
        {
            foreach (var category in _statsService.GetMedicineCountByCategory())
            {
                Console.WriteLine($"{category.Key}: {category.Value} leków");
            }
        }

        public void ShowTopSellingMedicines()
        {
            var medicines = _statsService.GetTopSellingMedicines();
            if (medicines.Count == 0)
            {
                Console.WriteLine("Brak danych o sprzedaży.");
                return;
            }

            foreach (var m in medicines)
            {
                Console.WriteLine($"{m.MedicineName} | Sprzedano: {m.TotalQuantitySold} | Przychód: {m.TotalRevenue:F2} PLN");
            }
        }
    }
}