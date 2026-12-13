using Gemini.DTO;
using Gemini.Services;

namespace Gemini.UI
{
    public class InventoryMenu
    {
        private readonly IInventoryService _inventoryService;
        private readonly IPharmacyService _pharmacyService;
        private readonly IMedicineService _medicineService;
        private readonly PharmacyMenu _pharmacyMenu;
        private readonly MedicineMenu _medicineMenu;

        public InventoryMenu(
            IInventoryService inventoryService,
            IPharmacyService pharmacyService,
            IMedicineService medicineService,
            PharmacyMenu pharmacyMenu,
            MedicineMenu medicineMenu)
        {
            _inventoryService = inventoryService;
            _pharmacyService = pharmacyService;
            _medicineService = medicineService;
            _pharmacyMenu = pharmacyMenu;
            _medicineMenu = medicineMenu;
        }

        public List<InventoryItemDto> ShowAll()
        {
            var items = _inventoryService.GetAll();

            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                Console.WriteLine(
                    $"{i + 1}. {item.PharmacyName} | {item.MedicineName} | " +
                    $"Ilość: {item.Quantity} | Ważność: {item.ExpiryDate:dd.MM.yyyy} | " +
                    $"Partia: {item.BatchNumber}");
            }

            return items;
        }

        public void Add()
        {
            _pharmacyMenu.ShowAll();
            int pharmacyId = ConsoleHelper.ReadInt("ID apteki: ");

            _medicineMenu.ShowAll();
            int medicineId = ConsoleHelper.ReadInt("ID leku: ");

            if (_pharmacyService.GetById(pharmacyId) == null || _medicineService.GetById(medicineId) == null)
            {
                Console.WriteLine("Nie znaleziono apteki lub leku.");
                return;
            }

            int quantity = ConsoleHelper.ReadInt("Ilość: ");
            if (quantity < 0)
            {
                Console.WriteLine("Nieprawidłowa ilość.");
                return;
            }

            DateTime expiryDate = ConsoleHelper.ReadDate("Data ważności (rrrr-mm-dd): ");
            string batchNumber = ConsoleHelper.ReadString("Numer partii: ");

            _inventoryService.Add(new CreateInventoryDto
            {
                PharmacyId = pharmacyId,
                MedicineId = medicineId,
                Quantity = quantity,
                ExpiryDate = expiryDate,
                BatchNumber = batchNumber
            });

            Console.WriteLine("Dodano lek do magazynu!");
        }

        public void EditQuantity()
        {
            var items = ShowAll();
            int index = ConsoleHelper.ReadInt("Numer pozycji: ") - 1;

            if (index < 0 || index >= items.Count)
            {
                Console.WriteLine("Nieprawidłowa pozycja.");
                return;
            }

            int quantity = ConsoleHelper.ReadInt("Nowa ilość: ");

            Console.WriteLine(_inventoryService.UpdateQuantity(items[index].Id, quantity)
                ? "Zaktualizowano stan magazynowy!"
                : "Nieprawidłowa ilość lub pozycja.");
        }

        public void Delete()
        {
            var items = ShowAll();
            int index = ConsoleHelper.ReadInt("Numer pozycji: ") - 1;

            if (index < 0 || index >= items.Count)
            {
                Console.WriteLine("Nieprawidłowa pozycja.");
                return;
            }

            Console.WriteLine(_inventoryService.Delete(items[index].Id)
                ? "Usunięto pozycję z magazynu!"
                : "Nie udało się usunąć pozycji.");
        }
    }
}