using Gemini.DTO;
using Gemini.Services;

namespace Gemini.UI
{
    public class UserMenu
    {
        private readonly IUserService _userService;
        private readonly IPharmacyService _pharmacyService;
        private readonly PharmacyMenu _pharmacyMenu;
        private readonly AppSession _session;

        public UserMenu(
            IUserService userService,
            IPharmacyService pharmacyService,
            PharmacyMenu pharmacyMenu,
            AppSession session)
        {
            _userService = userService;
            _pharmacyService = pharmacyService;
            _pharmacyMenu = pharmacyMenu;
            _session = session;
        }

        public void ShowCashiers()
        {
            var cashiers = _userService.GetAllCashiers();
            if (cashiers.Count == 0)
            {
                Console.WriteLine("Brak zarejestrowanych kasjerów.");
                return;
            }

            foreach (var c in cashiers)
            {
                Console.WriteLine($"{c.Id}. {c.Username} | {c.Email} | Apteka: {c.PharmacyName}");
            }
        }

        public void AddCashier()
        {
            if (!EnsureAdmin()) return;

            if (_pharmacyService.GetAll().Count == 0)
            {
                Console.WriteLine("Najpierw dodaj przynajmniej jedną aptekę.");
                return;
            }

            var dto = new CreateUserDto
            {
                Username = ConsoleHelper.ReadString("Login (Username): "),
                Password = ConsoleHelper.ReadString("Hasło: "),
                Email = ConsoleHelper.ReadString("Email: ")
            };

            Console.WriteLine("\nPrzypisz kasjera do jednej apteki:");
            _pharmacyMenu.ShowAll();
            dto.PharmacyId = ConsoleHelper.ReadInt("ID apteki: ");

            _userService.AddCashier(dto);
            Console.WriteLine("Dodano kasjera i przypisano do apteki!");
        }

        public void EditCashier()
        {
            if (!EnsureAdmin()) return;

            ShowCashiers();
            int id = ConsoleHelper.ReadInt("ID kasjera do edycji: ");

            var existing = _userService.GetById(id);
            if (existing == null || existing.RoleName != "Cashier")
            {
                Console.WriteLine("Nie znaleziono kasjera.");
                return;
            }

            var dto = new CreateUserDto
            {
                Username = ConsoleHelper.ReadString("Nowy login (Username): "),
                Password = ConsoleHelper.ReadString("Nowe hasło: "),
                Email = ConsoleHelper.ReadString("Nowy email: ")
            };

            Console.WriteLine("\nWybierz przypisaną aptekę:");
            _pharmacyMenu.ShowAll();
            dto.PharmacyId = ConsoleHelper.ReadInt("ID apteki: ");

            if (_userService.UpdateCashier(id, dto))
            {
                Console.WriteLine("Zaktualizowano dane kasjera!");
                if (_session.CurrentUser.Id == id)
                {
                    _session.CurrentUser = _userService.GetById(id)!;
                    _session.CurrentPharmacy = _pharmacyService.GetById(dto.PharmacyId);
                }
            }
        }

        public void DeleteCashier()
        {
            if (!EnsureAdmin()) return;

            ShowCashiers();
            int id = ConsoleHelper.ReadInt("ID kasjera do usunięcia: ");

            if (_session.CurrentUser.Id == id)
            {
                Console.WriteLine("Nie możesz usunąć aktualnie zalogowanego użytkownika.");
                return;
            }

            Console.WriteLine(_userService.DeleteCashier(id)
                ? "Usunięto (lub dezaktywowano) kasjera!"
                : "Nie znaleziono kasjera.");
        }

        public void SwitchActiveUser()
        {
            Console.WriteLine("=== WYBIERZ AKTYWNEGO UŻYTKOWNIKA ===");
            foreach (var u in _userService.GetAllUsers())
            {
                string activeTag = u.Id == _session.CurrentUser.Id ? " [AKTYWNY]" : "";
                Console.WriteLine($"{u.Id}. {u.Username} ({u.RoleName}) | Apteka: {u.PharmacyName}{activeTag}");
            }

            int id = ConsoleHelper.ReadInt("\nPodaj ID użytkownika: ");
            var selected = _userService.GetById(id);
            if (selected == null)
            {
                Console.WriteLine("Nie znaleziono użytkownika.");
                return;
            }

            _session.CurrentUser = selected;

            if (selected.PharmacyId.HasValue)
                _session.CurrentPharmacy = _pharmacyService.GetById(selected.PharmacyId.Value);

            Console.WriteLine($"Zalogowano jako: {selected.Username} [{selected.RoleName}]");
        }

        private bool EnsureAdmin()
        {
            if (_session.IsAdmin) return true;

            Console.WriteLine("Brak uprawnień! Tylko Administrator może zarządzać kasjerami.");
            return false;
        }
    }
}