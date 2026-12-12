using CinemaNetworkManagement.DTO.DTOs;
using CinemaNetworkManagement.DTO.Results;
using CinemaNetworkManagement.Logic;
using CinemaNetworkManagement.Utils;

namespace CinemaNetworkManagement.ConsoleApp;

internal class ConsoleMenu
{
    private readonly ICinemaNetwork _network;
    private readonly IEmployeeManager _employees;
    private readonly ITicketManager _tickets;

    public ConsoleMenu(ICinemaNetwork network, IEmployeeManager employees, ITicketManager tickets)
    {
        _network = network;
        _employees = employees;
        _tickets = tickets;
    }

    public void Run()
    {
        while (true)
        {
            List<CinemaResult> activeCinemas = _network.GetCinemas().FindAll(cinema => cinema.IsActive);
            Console.WriteLine("\n0. Zakoncz\n-1. Dodaj kino");
            activeCinemas.Display(cinema => $"ID kina: {cinema.Id} | {cinema.Name}");
            int? cinemaId = ReadChoice("Wybierz kino po ID lub wpisz numer polecenia",
                [.. activeCinemas.Select(cinema => cinema.Id), 0, -1]);
            if (cinemaId is null or 0)
                return;
            if (cinemaId == -1)
            {
                AddCinema();
                continue;
            }

            CinemaResult selectedCinema = activeCinemas.First(cinema => cinema.Id == cinemaId);
            RunCinemaMenu(selectedCinema);
        }
    }

    private void RunCinemaMenu(CinemaResult cinema)
    {
        while (true)
        {
            Console.WriteLine($"\n{cinema.Name} | {cinema.AddressLine}, {cinema.City}");
            Console.WriteLine("""
                REPERTUAR I BILETY
                1. Kup licencje na film
                2. Sprzedaj bilet

                ZARZADZANIE KINEM
                3. Dodaj sale
                4. Zatrudnij pracownika
                5. Zwolnij pracownika
                6. Usun kino z sieci

                0. Wroc
                """);
            int? operation = ReadChoice("Wybierz operacje", [0, 1, 2, 3, 4, 5, 6]);
            switch (operation)
            {
                case null:
                case 0:
                    return;
                case 1:
                    BuyLicense();
                    break;
                case 2:
                    RunTicketPurchase(cinema.Id);
                    break;
                case 3:
                    AddRoom(cinema.Id);
                    break;
                case 4:
                    Hire(cinema.Id);
                    break;
                case 5:
                    Fire(cinema.Id);
                    break;
                case 6:
                    if (RemoveCinema(cinema.Id))
                        return;
                    break;
            }
        }
    }

    private void AddCinema()
    {
        string? name = ReadText("Nazwa kina");
        string? city = ReadText("Miasto");
        string? address = ReadText("Adres");
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(city) || string.IsNullOrWhiteSpace(address))
        {
            Console.WriteLine("Podaj nazwe, miasto i adres kina.");
            return;
        }

        int? id = _network.AddCinema(new AddCinemaDto(name, city, address));
        Console.WriteLine(id.HasValue ? $"Dodano kino. ID kina: {id}." : "Nie udalo sie dodac kina.");
    }

    private void AddRoom(int cinemaId)
    {
        string? name = ReadText("Nazwa sali");
        if (string.IsNullOrWhiteSpace(name) ||
            !int.TryParse(ReadText("Liczba rzedow"), out int rows) || rows <= 0 ||
            !int.TryParse(ReadText("Liczba miejsc w rzedzie"), out int seatsPerRow) || seatsPerRow <= 0)
        {
            Console.WriteLine("Podaj nazwe sali i dodatnia liczbe rzedow oraz miejsc.");
            return;
        }

        int? id = _network.AddRoom(cinemaId, name, rows, seatsPerRow);
        Console.WriteLine(id.HasValue ? $"Dodano sale. ID sali: {id}." : "Nie udalo sie dodac sali.");
    }

    private void Fire(int cinemaId)
    {
        List<EmployeeResult> cinemaEmployees = _employees.GetEmployees()
            .FindAll(employee => employee.CinemaId == cinemaId);
        ShowEmployees(cinemaEmployees);
        if (cinemaEmployees.Count == 0)
            return;

        int? employeeId = ReadChoice("Podaj ID pracownika do zwolnienia (0 = wroc)",
            [.. cinemaEmployees.Select(employee => employee.Id), 0]);
        if (employeeId is int id && id != 0)
            Console.WriteLine(_employees.FireEmployee(id, DateTime.Today)
                ? "Zakonczono umowe. Pozostaje w historii pracownika."
                : "Nie udalo sie zakonczyc umowy z dzisiejsza data.");
    }

    private static void ShowEmployees(List<EmployeeResult> employees)
    {
        if (employees.Count == 0)
            Console.WriteLine("Brak pracownikow na tej liscie.");
        employees.Display(employee => $"{employee.Description} | {employee.Position ?? "bez aktywnej umowy"}");
    }

    private void Hire(int cinemaId)
    {
        List<EmployeeResult> available = _employees.GetEmployees()
            .FindAll(employee => employee.CinemaId == null);
        ShowEmployees(available);
        Console.WriteLine("0. Dodaj nowego pracownika");
        int? selectedId = ReadChoice("Wybierz ID pracownika", [.. available.Select(employee => employee.Id), 0]);
        if (selectedId == null)
            return;

        NewEmployeeDto? newEmployee = null;
        if (selectedId == 0)
        {
            string? firstName = ReadText("Imie");
            string? lastName = ReadText("Nazwisko");
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                Console.WriteLine("Imie i nazwisko sa wymagane.");
                return;
            }

            newEmployee = new NewEmployeeDto(firstName, lastName);
        }

        string? position = ReadText("Stanowisko");
        if (string.IsNullOrWhiteSpace(position) || !decimal.TryParse(ReadText("Pensja"), out decimal salary) ||
            !AmountLimits.IsValidSalary(salary))
        {
            Console.WriteLine("Podaj stanowisko i dodatnia pensje (do 16 cyfr przed przecinkiem).");
            return;
        }

        EmploymentDto employment = new EmploymentDto(cinemaId, position, salary, DateTime.Today);
        int? employeeId = newEmployee == null
            ? _employees.HireEmployee(selectedId.Value, employment)
            : _employees.HireNewEmployee(newEmployee, employment);
        Console.WriteLine(employeeId.HasValue ? $"Zatrudniono pracownika o ID {employeeId}." : "Nie udalo sie zatrudnic pracownika.");
    }

    private bool RemoveCinema(int cinemaId)
    {
        CinemaDeactivationResult result = _network.DeactivateCinema(cinemaId);
        Console.WriteLine(result switch
        {
            CinemaDeactivationResult.Removed => "Usunieto kino z sieci.",
            CinemaDeactivationResult.ActiveEmployments => "Najpierw zakoncz aktywne umowy pracownikow tego kina.",
            CinemaDeactivationResult.CinemaUnavailable => "Kino jest niedostepne.",
            _ => "Nie udalo sie usunac kina."
        });
        return result is CinemaDeactivationResult.Removed or CinemaDeactivationResult.CinemaUnavailable;
    }

    private void BuyLicense()
    {
        string? title = ReadText("Tytul");
        if (string.IsNullOrWhiteSpace(title) ||
            !decimal.TryParse(ReadText("Koszt licencji"), out decimal cost) || !AmountLimits.IsValidLicenseCost(cost))
        {
            Console.WriteLine("Podaj tytul filmu i nieujemny koszt licencji (do 16 cyfr przed przecinkiem).");
            return;
        }

        MovieResult? movie = _tickets.BuyLicense(new BuyLicenseDto(title, cost));
        Console.WriteLine(movie == null ? "Nie udalo sie kupic licencji."
            : $"Kupiono licencje dla calej sieci. ID filmu: {movie.Id} | {movie.Title}");
    }

    private void RunTicketPurchase(int cinemaId)
    {
        List<MovieResult> films = _tickets.GetMovies();
        List<RoomResult> rooms = _network.GetRooms(cinemaId);
        if (films.Count == 0 || rooms.Count == 0)
        {
            Console.WriteLine("Do sprzedazy biletu potrzebujesz filmu z licencja i sali.");
            return;
        }

        films.Display(film => $"ID filmu: {film.Id} | {film.Title}");
        int? filmId = films.Count == 1
            ? films[0].Id
            : ReadChoice("Wybierz film po ID (0 = wroc)", [.. films.Select(film => film.Id), 0]);
        if (filmId is null or 0)
            return;

        rooms.Display(room => $"ID sali: {room.Id} | {room.Name}");
        int? roomId = rooms.Count == 1
            ? rooms[0].Id
            : ReadChoice("Wybierz sale po ID (0 = wroc)", [.. rooms.Select(room => room.Id), 0]);
        if (roomId is null or 0)
            return;

        SeatPoolResult? pool = _tickets.GetSeatPool(cinemaId, roomId.Value, filmId.Value);
        if (pool == null || pool.AvailableSeatCount == 0)
        {
            Console.WriteLine("Brak wolnych miejsc na ten film w wybranej sali.");
            return;
        }

        Console.WriteLine($"{pool.MovieTitle} | {pool.RoomName}");
        List<int> rows = pool.AvailableRows;
        Console.WriteLine($"Dostepne rzedy: {string.Join(", ", rows)}");
        int? row = ReadChoice("Wybierz rzad (0 = wroc)", [.. rows, 0]);
        if (row is null or 0)
            return;

        List<int> seats = _tickets.GetAvailableSeatsInRow(cinemaId, roomId.Value, filmId.Value, row.Value);
        Console.WriteLine($"Dostepne miejsca w rzedzie {row}: {string.Join(", ", seats)}");
        int? seat = ReadChoice("Wybierz miejsce (0 = wroc)", [.. seats, 0]);
        if (seat is null or 0)
            return;

        Console.WriteLine($"1. Normalny - {pool.RegularPrice:0.00} zl");
        Console.WriteLine($"2. Ulgowy - {pool.ReducedPrice:0.00} zl");
        int? type = ReadChoice("Wybierz rodzaj biletu (0 = wroc)", [1, 2, 0]);
        if (type is null or 0)
            return;

        TicketResult? ticket = _tickets.SellTicket(cinemaId, roomId.Value, filmId.Value, row.Value, seat.Value,
            isReduced: type == 2);
        Console.WriteLine(ticket == null
            ? "Nie udalo sie kupic biletu."
            : $"Sprzedano bilet nr {ticket.Id}. Rzad {ticket.Row}, miejsce {ticket.SeatNumber}, cena {ticket.Price:0.00} zl.");
    }

    private static string? ReadText(string question)
    {
        Console.Write($"{question}: ");
        return Console.ReadLine()?.Trim();
    }

    private static int? ReadChoice(string question, List<int> options)
    {
        while (true)
        {
            Console.Write($"{question}: ");
            string? input = Console.ReadLine();
            if (input == null)
            {
                Console.WriteLine("Koniec wprowadzania danych.");
                return null;
            }

            if (int.TryParse(input, out int choice) && options.Contains(choice))
                return choice;

            Console.WriteLine("Wpisz jeden z podanych numerow.");
        }
    }
}
