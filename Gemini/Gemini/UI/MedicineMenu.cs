using Gemini.DTO;
using Gemini.Services;

namespace Gemini.UI
{
    public class MedicineMenu
    {
        private readonly IMedicineService _medicineService;
        private readonly ICategoryService _categoryService;

        public MedicineMenu(IMedicineService medicineService, ICategoryService categoryService)
        {
            _medicineService = medicineService;
            _categoryService = categoryService;
        }

        public void ShowAll()
        {
            foreach (var m in _medicineService.GetAll())
            {
                Console.WriteLine(
                    $"{m.Id}. {m.Name} | {m.Price:F2} PLN | {m.CategoryName} | " +
                    $"Recepta: {(m.RequiresPrescription ? "Tak" : "Nie")}");
            }
        }

        public void Add()
        {
            var dto = new CreateMedicineDto
            {
                Name = ConsoleHelper.ReadString("Nazwa leku: "),
                Price = ConsoleHelper.ReadDecimal("Cena: "),
                Barcode = ConsoleHelper.ReadString("Kod kreskowy: "),
                RequiresPrescription = ConsoleHelper.ReadYesNo("Czy wymaga recepty? (t/n): ")
            };

            ShowCategories();
            int categoryId = ConsoleHelper.ReadInt("ID kategorii: ");

            if (_categoryService.GetById(categoryId) == null)
            {
                Console.WriteLine("Nie znaleziono kategorii.");
                return;
            }

            dto.CategoryId = categoryId;
            _medicineService.Add(dto);

            Console.WriteLine("Dodano lek!");
        }

        public void Edit()
        {
            ShowAll();
            int id = ConsoleHelper.ReadInt("ID leku: ");

            if (_medicineService.GetById(id) == null)
            {
                Console.WriteLine("Nie znaleziono leku.");
                return;
            }

            var dto = new CreateMedicineDto
            {
                Name = ConsoleHelper.ReadString("Nowa nazwa: "),
                Price = ConsoleHelper.ReadDecimal("Nowa cena: "),
                Barcode = ConsoleHelper.ReadString("Nowy kod kreskowy: "),
                RequiresPrescription = ConsoleHelper.ReadYesNo("Czy wymaga recepty? (t/n): ")
            };

            ShowCategories();
            int categoryId = ConsoleHelper.ReadInt("ID kategorii: ");

            if (_categoryService.GetById(categoryId) == null)
            {
                Console.WriteLine("Nie znaleziono kategorii.");
                return;
            }

            dto.CategoryId = categoryId;
            _medicineService.Update(id, dto);

            Console.WriteLine("Zaktualizowano lek!");
        }

        public void Delete()
        {
            ShowAll();
            int id = ConsoleHelper.ReadInt("ID leku: ");

            Console.WriteLine(_medicineService.Delete(id)
                ? "Usunięto lek!"
                : "Nie znaleziono leku.");
        }

        public void ShowCategories()
        {
            foreach (var c in _categoryService.GetAll())
            {
                Console.WriteLine($"{c.Id}. {c.Name}");
            }
        }

        public void AddCategory()
        {
            string name = ConsoleHelper.ReadString("Nazwa kategorii: ");
            _categoryService.Add(new CreateCategoryDto { Name = name });
            Console.WriteLine("Dodano kategorię!");
        }
    }
}