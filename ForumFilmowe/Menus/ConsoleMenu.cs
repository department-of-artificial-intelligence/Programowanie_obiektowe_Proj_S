using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Services.Exceptions;
using Services.Interfaces;

namespace ForumFilmowe.Menus
{
    public class ConsoleMenu : IUserInterface
    {
        private readonly IAuthService _authService;
        private readonly CatalogMenu _catalogMenu;
        private readonly RentalMenu _rentalMenu;
        private readonly ForumMenu _forumMenu;

        public ConsoleMenu(IAuthService authService,
            IMovieService movieService,
            IRentalService rentalService,
            IForumService forumService)
        {
            _authService = authService;
            _rentalMenu = new RentalMenu(rentalService);
            _forumMenu = new ForumMenu(authService, forumService, rentalService);
            _catalogMenu = new CatalogMenu(authService, movieService, _rentalMenu, _forumMenu);
        }

        public async Task RunAsync()
        {
            try
            {
                while (true)
                {
                    var user = _authService.CurrentUser;
                    ConsoleHelper.Heading("FORUM FILMOWE   /   Wypożyczalnia");
                    if (user == null)
                    {
                        Console.WriteLine("  1  Katalog filmów       2  Forum");
                        Console.WriteLine("  3  Zaloguj się          4  Załóż konto");
                    }
                    else
                    {
                        string role = "użytkownik";
                        if (user.IsAdmin)
                        {
                            role = "administrator";
                        }
                        else if (user.IsReviewer)
                        {
                            role = "recenzent";
                        }

                        Console.WriteLine($"  {user.Username}  •  {role}");
                        Console.WriteLine("  1  Katalog filmów       2  Forum");
                        Console.WriteLine("  3  Moje wypożyczenia    4  Moja kolejka");
                        Console.WriteLine("  5  Moje wpisy           6  Wyloguj się");
                        if (user.IsAdmin)
                        {
                            Console.WriteLine("  7  Zarządzaj filmami    8  Moderacja");
                        }
                    }

                    Console.WriteLine("  0  Zakończ");
                    try
                    {
                        switch (ConsoleHelper.Ask("Wybór"))
                        {
                            case "0":
                                return;
                            case "1":
                                await _catalogMenu.Catalog();
                                break;
                            case "2":
                                await _forumMenu.Forum();
                                break;
                            case "3" when user == null:
                                await _authService.LoginAsync(ConsoleHelper.Ask("Login"), ConsoleHelper.Password("Hasło"));
                                await Welcome();
                                break;
                            case "4" when user == null:
                                await Register();
                                break;
                            case "3":
                                await _rentalMenu.History();
                                break;
                            case "4":
                                await _rentalMenu.Queue();
                                break;
                            case "5":
                                await _forumMenu.MyEntries();
                                break;
                            case "6" when user != null:
                                _authService.Logout();
                                ConsoleHelper.Success("Wylogowano.");
                                break;
                            case "7" when user?.IsAdmin == true:
                                await _catalogMenu.AdminMovies();
                                break;
                            case "8" when user?.IsAdmin == true:
                                await _forumMenu.Moderation();
                                break;
                            default:
                                ConsoleHelper.Warn("Wybierz pozycję z menu.");
                                break;
                        }
                    }
                    catch (BusinessException ex)
                    {
                        ConsoleHelper.Warn(ex.Message);
                    }
                    catch (OperationCanceledException)
                    {
                        ConsoleHelper.Warn("Anulowano.");
                    }
                    catch (DbUpdateException)
                    {
                        ConsoleHelper.Warn("Nie zapisano zmian. Sprawdź bieżący stan danych.");
                    }
                    catch (DbException)
                    {
                        ConsoleHelper.Warn("Błąd połączenia lub zapisu. Sprawdź stan bazy i spróbuj ponownie.");
                    }
                }
            }
            catch (EndOfStreamException) { }
        }

        private async Task Welcome()
        {
            ConsoleHelper.Success($"Witaj, {_authService.CurrentUser!.FirstName}!");
            await _rentalMenu.ShowReadyMovies();
        }

        private async Task Register()
        {
            ConsoleHelper.Heading("Nowe konto   /   wpisz ! aby anulować");
            var name = ConsoleHelper.Ask("Imię");
            var login = ConsoleHelper.Ask("Login (3–40 znaków)");
            var email = ConsoleHelper.Ask("E-mail");
            var password = ConsoleHelper.Password("Hasło (8–128 znaków)");
            if (password != ConsoleHelper.Password("Powtórz hasło"))
            {
                throw new BusinessException("Hasła różnią się.");
            }

            await _authService.RegisterAsync(login, name, email, password);
            await Welcome();
        }
    }
}
