using Gemini.DTO;
using Gemini.Services;

namespace Gemini.UI
{
    public class PharmacyMenu
    {
        private readonly IPharmacyService _pharmacyService;

        public PharmacyMenu(IPharmacyService pharmacyService)
        {
            _pharmacyService = pharmacyService;
        }

        public void ShowAll()
        {
            foreach (var p in _pharmacyService.GetAll())
            {
                Console.WriteLine($"{p.Id}. {p.Name} | {p.City} | {p.Address} | {p.PostalCode} | {p.Phone}");
            }
        }

        public void Add()
        {
            var dto = new CreatePharmacyDto
            {
                Name = ConsoleHelper.ReadString("Nazwa: "),
                City = ConsoleHelper.ReadString("Miasto: "),
                Address = ConsoleHelper.ReadString("Adres: "),
                PostalCode = ConsoleHelper.ReadString("Kod pocztowy: "),
                Phone = ConsoleHelper.ReadString("Telefon: ")
            };

            _pharmacyService.Add(dto);
            Console.WriteLine("Dodano aptekę!");
        }

        public void Edit()
        {
            ShowAll();
            int id = ConsoleHelper.ReadInt("ID apteki: ");

            if (_pharmacyService.GetById(id) == null)
            {
                Console.WriteLine("Nie znaleziono apteki.");
                return;
            }

            var dto = new CreatePharmacyDto
            {
                Name = ConsoleHelper.ReadString("Nowa nazwa: "),
                City = ConsoleHelper.ReadString("Nowe miasto: "),
                Address = ConsoleHelper.ReadString("Nowy adres: "),
                PostalCode = ConsoleHelper.ReadString("Nowy kod pocztowy: "),
                Phone = ConsoleHelper.ReadString("Nowy telefon: ")
            };

            _pharmacyService.Update(id, dto);
            Console.WriteLine("Zaktualizowano aptekę!");
        }

        public void Delete()
        {
            ShowAll();
            int id = ConsoleHelper.ReadInt("ID apteki: ");

            Console.WriteLine(_pharmacyService.Delete(id)
                ? "Usunięto aptekę!"
                : "Nie znaleziono apteki.");
        }
    }
}