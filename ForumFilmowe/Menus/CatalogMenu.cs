using System.ComponentModel;
using System.Diagnostics;
using Model.Enums;
using Services.DTO.Movies;
using Services.Services;
using Services.Exceptions;
using Services.Interfaces;

namespace ForumFilmowe.Menus
{
    internal class CatalogMenu
    {
        private readonly IAuthService _authService;
        private readonly IMovieService _movieService;
        private readonly RentalMenu _rentalMenu;
        private readonly ForumMenu _forumMenu;

        public CatalogMenu(IAuthService authService,
            IMovieService movieService,
            RentalMenu rentalMenu,
            ForumMenu forumMenu)
        {
            _authService = authService;
            _movieService = movieService;
            _rentalMenu = rentalMenu;
            _forumMenu = forumMenu;
        }

        private static string Score(MovieDto m)
        {
            return m.ReviewerGrade?.ToString("0.0") ?? "brak ocen";
        }

        private static void ListMovies(List<MovieDto> list)
        {
            if (list.Count == 0)
            {
                ConsoleHelper.Warn("Nie znaleziono filmów.");
            }

            foreach (var m in list)
            {
                string status = m.IsAvailable ? "dostępny" : "zajęty";
                if (!m.IsActiveInCatalog)
                {
                    status = "wycofany";
                }

                Console.WriteLine($"  {m.Id,3}  {m.Title} ({m.YearOfRelease})  •  {Score(m)}  •  {status}");
            }
        }

        private static void Categories()
        {
            Console.WriteLine("  " + string.Join("  ", Enum.GetValues<Category>().Select(c => $"{(int)c + 1} {c}")));
        }

        public async Task Catalog()
        {
            string term = "";
            Category? category = null;
            bool onlyFree = false;
            while (true)
            {
                ConsoleHelper.Heading("Katalog   /   ID • film • ocena • dostępność");
                var list = term == "" && category == null && !onlyFree
                    ? await _movieService.GetMoviesAsync()
                    : await _movieService.SearchMoviesAsync(term, category, onlyFree);
                ListMovies(list);
                var choice = ConsoleHelper.Ask("ID filmu | F – filtruj | W – wszystkie | 0 – wróć").ToUpperInvariant();
                if (choice == "0")
                {
                    return;
                }

                if (choice == "F")
                {
                    term = ConsoleHelper.Ask("Tytuł, reżyser lub aktor (Enter = dowolny)");
                    Categories();
                    int value = ConsoleHelper.Number("Kategoria (Enter = wszystkie)", 0, Enum.GetValues<Category>().Length, 0);
                    category = value == 0 ? null : (Category)(value - 1);
                    onlyFree = ConsoleHelper.Confirm("Tylko dostępne?");
                }
                else if (choice == "W")
                {
                    term = "";
                    category = null;
                    onlyFree = false;
                }
                else if (int.TryParse(choice, out int id) && list.Any(m => m.Id == id))
                {
                    await Details(id);
                }
                else
                {
                    ConsoleHelper.Warn("Wybierz ID z listy.");
                }
            }
        }

        private async Task Details(int id)
        {
            while (true)
            {
                var m = await _movieService.GetMovieByIdAsync(id) ?? throw new BusinessException("Film został wycofany.");
                ConsoleHelper.Heading($"{m.Title} ({m.YearOfRelease})");
                Console.WriteLine($"  Reżyseria: {m.Director}   •   Produkcja: {m.Producer}");
                Console.WriteLine($"  Kategorie: {string.Join(", ", m.Categories)}   •   Nagrody: {m.AwardCount}");
                Console.WriteLine($"  Ocena recenzentów: {Score(m)}   •   Liczba wypożyczeń: {m.RentalCount}");
                foreach (var a in m.Actors)
                {
                    Console.WriteLine($"  {a.FirstName} {a.LastName}   —   {a.CharacterName ?? "obsada"}");
                }

                Console.WriteLine(m.IsAvailable ? "  Film dostępny" : "  Film wypożyczony lub zarezerwowany");
                Console.WriteLine("  1  Forum filmu     2  Zwiastun     0  Wróć");
                if (_authService.CurrentUser != null)
                {
                    Console.WriteLine(m.IsAvailable ? "  3  Wypożycz" : "  3  Dołącz do kolejki");
                }

                if (_authService.CurrentUser?.IsReviewer == true)
                {
                    Console.WriteLine("  4  Napisz recenzję");
                }

                switch (ConsoleHelper.Ask("Wybór"))
                {
                    case "0":
                        return;
                    case "1":
                        await _forumMenu.Forum(id);
                        break;
                    case "2":
                        Trailer(m.TrailerUrl);
                        break;
                    case "3" when _authService.CurrentUser != null:
                        if (m.IsAvailable)
                        {
                            await _rentalMenu.Rent(id);
                        }
                        else
                        {
                            await _rentalMenu.JoinQueue(id);
                        }
                        return;
                    case "4" when _authService.CurrentUser?.IsReviewer == true:
                        await _forumMenu.AddReview(id);
                        return;
                    default:
                        ConsoleHelper.Warn("Wybierz pozycję z menu.");
                        break;
                }
            }
        }

        private static void Trailer(string? url)
        {
            if (string.IsNullOrEmpty(url) || !MovieService.IsTrailer(url))
            {
                ConsoleHelper.Warn("Brak dostępnego zwiastuna w YouTube.");
                return;
            }

            Console.WriteLine("  " + url);
            if (!ConsoleHelper.Confirm("Otworzyć w przeglądarce?"))
            {
                return;
            }
            try
            {
                Process.Start(new ProcessStartInfo(new Uri(url).AbsoluteUri) { UseShellExecute = true });
            }
            catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or NotSupportedException)
            {
                ConsoleHelper.Warn("Skopiuj powyższy link do przeglądarki.");
            }
        }

        public async Task AdminMovies()
        {
            ConsoleHelper.Heading("Administracja   /   Filmy");
            var all = await _movieService.GetAdminCatalogAsync();
            ListMovies(all);
            var choice = ConsoleHelper.Ask("1 – dodaj | 2 – edytuj | 3 – wycofaj lub przywróć | 0 – wróć");
            if (choice == "0")
            {
                return;
            }

            if (choice == "1")
            {
                int id = await _movieService.AddMovieAsync(MovieForm(null));
                ConsoleHelper.Success($"Dodano film o ID {id}.");
                return;
            }

            if (choice != "2" && choice != "3")
            {
                throw new BusinessException("Nieznana opcja.");
            }
            int movieId = ConsoleHelper.Number("ID filmu");
            var movie = all.SingleOrDefault(m => m.Id == movieId) ?? throw new BusinessException("Nieznany film.");
            if (choice == "2")
            {
                await _movieService.UpdateMovieAsync(MovieForm(movie));
                ConsoleHelper.Success("Zaktualizowano film.");
                return;
            }

            var action = movie.IsActiveInCatalog ? "Wycofać" : "Przywrócić";
            if (!ConsoleHelper.Confirm($"{action} „{movie.Title}”?"))
            {
                return;
            }

            await _movieService.SetActiveAsync(movieId, !movie.IsActiveInCatalog);
            ConsoleHelper.Success("Zmieniono status filmu.");
        }

        private static string Field(string label, string? current)
        {
            string value = ConsoleHelper.Ask(current == null ? label : $"{label} [{current}]");
            return value == "" ? current ?? "" : value;
        }

        private static UpdateMovieDto MovieForm(MovieDto? old)
        {
            ConsoleHelper.Heading("Dane filmu   /   ! anuluje, Enter zachowuje wartość w nawiasie");
            string title = Field("Tytuł", old?.Title);
            int year = ConsoleHelper.Number($"Rok [{old?.YearOfRelease}]", 1888, DateTime.Today.Year + 5, old?.YearOfRelease);
            string director = Field("Reżyser", old?.Director);
            string producer = Field("Producent", old?.Producer);
            int awards = ConsoleHelper.Number($"Liczba nagród [{old?.AwardCount ?? 0}]", 0, int.MaxValue, old?.AwardCount ?? 0);
            string trailer = Field("Adres YouTube (- usuwa)", old?.TrailerUrl);
            Categories();
            var categories = old?.Categories ?? new List<Category>();
            string ids = ConsoleHelper.Ask($"Numery kategorii po przecinku [{string.Join(", ", categories)}]");
            if (ids.Length > 0)
            {
                categories = new List<Category>();
                foreach (var token in ids.Split(','))
                {
                    if (!int.TryParse(token, out var i) || i < 1 || i > Enum.GetValues<Category>().Length)
                    {
                        throw new BusinessException("Nieprawidłowy numer kategorii.");
                    }

                    categories.Add((Category)(i - 1));
                }
            }

            var cast = old?.Actors ?? new List<MovieActorDto>();
            if (old == null || ConsoleHelper.Confirm("Wprowadzić obsadę od nowa?"))
            {
                cast = new List<MovieActorDto>();
                while (true)
                {
                    string first = ConsoleHelper.Ask("Imię aktora (Enter kończy obsadę)");
                    if (first == "")
                    {
                        break;
                    }
                    string last = ConsoleHelper.Ask("Nazwisko");
                    string role = ConsoleHelper.Ask("Rola (opcjonalna)");
                    cast.Add(new MovieActorDto
                    {
                        FirstName = first,
                        LastName = last,
                        CharacterName = role == "" ? null : role
                    });
                }
            }

            return new UpdateMovieDto
            {
                Id = old?.Id ?? 0,
                Title = title,
                YearOfRelease = year,
                Producer = producer,
                Director = director,
                AwardCount = awards,
                TrailerUrl = trailer == "-" ? "" : trailer,
                Categories = categories,
                Actors = cast
            };
        }
    }
}
