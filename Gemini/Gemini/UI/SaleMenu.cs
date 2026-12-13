using Gemini.DTO;
using Gemini.Services;

namespace Gemini.UI
{
    public class SaleMenu
    {
        private readonly ISaleService _saleService;
        private readonly IPharmacyService _pharmacyService;
        private readonly IMedicineService _medicineService;
        private readonly PharmacyMenu _pharmacyMenu;
        private readonly AppSession _session;

        public SaleMenu(
            ISaleService saleService,
            IPharmacyService pharmacyService,
            IMedicineService medicineService,
            PharmacyMenu pharmacyMenu,
            AppSession session)
        {
            _saleService = saleService;
            _pharmacyService = pharmacyService;
            _medicineService = medicineService;
            _pharmacyMenu = pharmacyMenu;
            _session = session;
        }

        public void SwitchActivePharmacy()
        {
            if (!_session.IsAdmin && _session.CurrentUser.PharmacyId.HasValue)
            {
                Console.WriteLine(
                    $"Kasjer {_session.CurrentUser.Username} jest przypisany wyłącznie do apteki: {_session.CurrentPharmacy?.Name}.");
                return;
            }

            _pharmacyMenu.ShowAll();
            int id = ConsoleHelper.ReadInt("Wybierz ID aktywnej apteki: ");

            var pharmacy = _pharmacyService.GetById(id);
            if (pharmacy == null)
            {
                Console.WriteLine("Nie znaleziono apteki.");
                return;
            }

            _session.CurrentPharmacy = pharmacy;
            Console.WriteLine($"Aktywna apteka zmieniona na: {pharmacy.Name} ({pharmacy.City})");
        }

        public void ProcessNewSale()
        {
            if (_session.CurrentPharmacy == null)
            {
                Console.WriteLine("Brak wybranej aktywnej apteki.");
                return;
            }

            var branch = _session.CurrentPharmacy;
            Console.WriteLine($"=== KASA FISKALNA [{branch.Name}] | Kasjer: {_session.CurrentUser.Username} ===");

            var stock = _saleService.GetAvailableStockForPharmacy(branch.Id);
            if (stock.Count == 0)
            {
                Console.WriteLine("Brak dostępnych leków na stanie w tej aptece.");
                return;
            }

            foreach (var item in stock)
            {
                var med = _medicineService.GetById(item.Id);
                string rx = med?.RequiresPrescription == true ? "[Recepta]" : "[OTC]";
                Console.WriteLine(
                    $"ID: {item.Id,-3} | {item.MedicineName,-20} | Stan: {item.Quantity,-4} szt. | Cena: {med?.Price:F2} PLN | {rx}");
            }

            int medicineId = ConsoleHelper.ReadInt("\nID leku do sprzedaży: ");
            int quantity = ConsoleHelper.ReadInt("Ilość: ");

            var selectedMed = _medicineService.GetById(medicineId);
            string? pesel = null;
            if (selectedMed?.RequiresPrescription == true)
            {
                pesel = ConsoleHelper.ReadString("Lek na receptę — podaj PESEL pacjenta: ");
            }

            var receipt = _saleService.ProcessSale(new CreateSaleDto
            {
                PharmacyId = branch.Id,
                MedicineId = medicineId,
                Quantity = quantity,
                PatientPesel = pesel
            });

            Console.WriteLine("\n--- PARAGON ---");
            Console.WriteLine($"Nr transakcji:  #{receipt.SaleId} ({receipt.SaleDate:dd.MM.yyyy HH:mm})");
            Console.WriteLine($"Kasjer:         {_session.CurrentUser.Username}");
            Console.WriteLine($"Apteka:         {receipt.PharmacyName}");
            Console.WriteLine($"Lek:            {receipt.MedicineName} x{receipt.Quantity} ({receipt.UnitPrice:F2} PLN/szt.)");
            Console.WriteLine($"RAZEM:          {receipt.TotalAmount:F2} PLN");
            Console.WriteLine($"Pozostały stan: {receipt.RemainingStock} szt.");
        }
    }
}