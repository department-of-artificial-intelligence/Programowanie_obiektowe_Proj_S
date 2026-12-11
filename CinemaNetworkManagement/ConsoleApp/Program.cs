using System.Globalization;
using CinemaNetworkManagement.ConsoleApp.Database;
using CinemaNetworkManagement.Dal;
using CinemaNetworkManagement.Logic;
using CinemaNetworkManagement.Model;

if (args.Contains("--db-demo"))
{
    CinemaSaveAndLoadCheck.Run();
    return 0;
}

InMemorySource source = new InMemorySource();
CinemaNetwork network = new CinemaNetwork("Siec kin", source);
EmployeeManager employees = new EmployeeManager(source, source);
MovieManager movies = new MovieManager(source);
ScreeningManager screenings = new ScreeningManager(source, source);

// Przykladowe dane na listach powstaja od nowa przy kazdym uruchomieniu.
DateTime start = new DateTime(2026, 11, 1);
DateTime end = new DateTime(2026, 12, 31);
Cinema exampleCinema = new Cinema(1, "Kino Namietnosci", "Czestochowa", "Kinowa 10, 42-200");
Cinema secondCinema = new Cinema(2, "Kino Chwila Zapomnienia", "Czestochowa", "Aleja Armii Krajowej 5");
Customer customer = new Customer(1, "Anna", "Nowak", "anna@lewandowska.com", 0);
bool added = network.AddCinema(exampleCinema) &&
    network.AddRoom(1, 1, "Sala 1", 3, 5) &&
    network.AddCinema(secondCinema) &&
    network.AddRoom(2, 2, "Sala 1", 2, 4) &&
    network.RegisterCustomer(1, customer) &&
    network.RegisterCustomer(2, new Customer(2, "Ewa", "Piwna", "ewa@brzechwa.com", 0)) &&
    employees.AddEmployee(new Employee(1, "Jan", "Pijany")) &&
    employees.HireEmployee(1, 1, 1, "Kasjer", 5000m, start) &&
    movies.AddMovieWithLicense(new Movie(1, "Przykladowy film", "Przygodowy", 120, 12, 1000m, start, end)) &&
    screenings.AddScreening(1, 1, 1, 1, new DateTime(2026, 12, 10, 18, 0, 0), 40m) &&
    screenings.AddScreening(2, 2, 2, 1, new DateTime(2026, 12, 10, 18, 0, 0), 40m);
if (!added)
{
    Console.WriteLine("Nie udalo sie przygotowac danych przykladowych.");
    return 1;
}

if (!args.Contains("--demo"))
{
    RunMenu(network, employees, movies, screenings);
    return 0;
}

// Po anulowaniu pierwszy bilet zostaje w historii, a to samo miejsce mozna sprzedac ponownie.
Screening exampleScreening = exampleCinema.Rooms[0].Screenings[0];
int chosenRow = exampleScreening.GetAvailableRows()[0];
int chosenSeat = exampleScreening.GetAvailableSeatsInRow(chosenRow)[0];
Ticket? regular = screenings.SellTicket(1, exampleScreening.Id, customer.Id, chosenRow, chosenSeat);
const int demoReducedTicketId = 2;
if (regular == null || !screenings.CancelTicket(exampleScreening.Id, regular.Id) ||
    screenings.SellTicket(demoReducedTicketId, exampleScreening.Id, customer.Id, chosenRow, chosenSeat, 25m) == null)
{
    Console.WriteLine("Nie udalo sie wykonac przykladu sprzedazy biletow.");
    return 1;
}

Console.WriteLine(network.Name);
foreach (Cinema cinema in network.GetCinemas())
{
    string status = cinema.IsActive ? "aktywne" : "nieaktywne";
    Console.WriteLine($"{cinema.Name} ({status}), {cinema.AddressLine}, {cinema.City}");
    foreach (ScreeningRoom room in cinema.Rooms)
    {
        Console.WriteLine($"  {room.Name} | miejsca: {room.Capacity}");
        foreach (Screening screening in room.Screenings)
        {
            string screeningStatus = screening.IsCancelled ? "odwolany" : "zaplanowany";
            Console.WriteLine($"    {screening.Movie.Title} | {screening.StartTime:g} – {screening.EndTime:HH:mm} | {screening.BasePrice:0.00} zl | {screeningStatus}");
            Console.WriteLine($"    Wolne miejsca: {screening.GetAvailableSeatCount()} z {room.Capacity}");
            List<int> availableRows = screening.GetAvailableRows();
            Console.WriteLine($"    Wolne rzedy: {string.Join(", ", availableRows)}");
            if (availableRows.Count > 0)
            {
                int row = availableRows[0];
                Console.WriteLine($"    Wolne miejsca w rzedzie {row}: {string.Join(", ", screening.GetAvailableSeatsInRow(row))}");
            }
            foreach (Ticket ticket in screening.Tickets)
            {
                string type = ticket.DiscountPercent > 0m ? "ulgowy" : "normalny";
                string ticketStatus = ticket.IsCancelled ? "anulowany" : "sprzedany";
                Console.WriteLine($"      Bilet {ticket.Id} ({type}): {ticket.Price:0.00} zl | rzad {ticket.Row}, miejsce {ticket.SeatNumber} | {ticketStatus}");
            }
        }
    }
}

foreach (Employee employee in employees.GetEmployees())
{
    Console.WriteLine($"{employee.FirstName} {employee.LastName} | umowy: {employee.EmploymentHistory.Count}");
    foreach (Employment employment in employee.EmploymentHistory)
        Console.WriteLine($"  {employment.Position}, {employment.Cinema.Name} | {employment.StartDate:d} – {employment.EndDate?.ToString("d") ?? "aktywna"}");
}

foreach (Movie movie in movies.GetMovies())
{
    Console.WriteLine($"Film: {movie.Title} | {movie.Genre} | {movie.DurationMinutes} min");
    Console.WriteLine($"  Licencja: {movie.LicenseValidFrom:d} – {movie.LicenseValidTo:d} | {movie.LicenseCost:0.00} zl");
}

return 0;

static void RunMenu(CinemaNetwork network, EmployeeManager employees, MovieManager movies, ScreeningManager screenings)
{
    List<Cinema> cinemas = network.GetCinemas().FindAll(cinema => cinema.IsActive);
    List<int> cinemaOptions = cinemas.Select(cinema => cinema.Id).Append(0).ToList();
    int nextTicketId = 1;
    while (true)
    {
        Console.WriteLine("\n0. Zakoncz");
        foreach (Cinema cinema in cinemas)
            Console.WriteLine($"ID kina: {cinema.Id} | {cinema.Name}");
        int? cinemaId = ReadChoice("Wybierz kino po ID", cinemaOptions);
        if (cinemaId is null or 0)
            return;

        Cinema cinemaChoice = cinemas.First(cinema => cinema.Id == cinemaId);
        while (true)
        {
            Console.WriteLine($"\n{cinemaChoice.Name}");
            Console.WriteLine("1. Informacje ogolne\n2. Pracownicy\n3. Repertuar i bilety\n4. Powrot do wyboru kin\n5. Wyjscie z programu");
            int? operation = ReadChoice("Wybierz operacje", [1, 2, 3, 4, 5]);
            if (operation is null or 5)
                return;
            if (operation == 4)
                break;

            switch (operation)
            {
                case 1:
                    Console.WriteLine($"{cinemaChoice.Name} | {cinemaChoice.AddressLine}, {cinemaChoice.City}");
                    break;
                case 2:
                    if (RunEmployeesMenu(cinemaChoice, employees))
                        operation = 4;
                    break;
                case 3:
                    if (RunRepertoireMenu(cinemaChoice, network, movies, screenings, ref nextTicketId))
                        operation = 4;
                    break;
            }

            if (operation == 4)
                break;
        }
    }
}

static bool RunEmployeesMenu(Cinema cinema, EmployeeManager employees)
{
   
    while (true)
    {
        Console.WriteLine($"\nPracownicy | {cinema.Name}");
        Console.WriteLine("1. Wyswietl pracownikow kina\n2. Zatrudnij pracownika\n3. Zwolnij pracownika po ID\n4. Wroc do menu kina\n5. Wroc do wyboru kin");
        int? operation = ReadChoice("Wybierz operacje", [1, 2, 3, 4, 5]);
        if (operation is null or 4 or 5)
            return operation == 5;

        List<Employee> cinemaEmployees = employees.GetEmployees()
            .FindAll(employee => employee.GetActiveEmployment()?.Cinema.Id == cinema.Id);
        switch (operation)
        {
            case 1:
                ShowEmployees(cinemaEmployees);
                break;
            case 2:
                Hire(cinema, employees);
                break;
            case 3:
                if (cinemaEmployees.Count == 0)
                {
                    Console.WriteLine("Brak zatrudnionych pracownikow w tym kinie.");
                    break;
                }

                ShowEmployees(cinemaEmployees);
                int? employeeId = ReadChoice("Podaj ID pracownika do zwolnienia (0 = wroc)",
                    [.. cinemaEmployees.Select(employee => employee.Id), 0]);
                if (employeeId is int id && id != 0)
                    Console.WriteLine(employees.FireEmployee(id, DateTime.Today)
                        ? "Zakonczono umowe. Pozostaje w historii pracownika."
                        : "Nie udalo sie zakonczyc umowy z dzisiejsza data.");
                break;
        }
    }
}

static void ShowEmployees(List<Employee> employees)
{
    if (employees.Count == 0)
        Console.WriteLine("Brak pracownikow na tej liscie.");
    foreach (Employee employee in employees)
        Console.WriteLine($"ID pracownika: {employee.Id} | {employee.FirstName} {employee.LastName} | {employee.GetActiveEmployment()?.Position ?? "bez aktywnej umowy"}");
}

static void Hire(Cinema cinema, EmployeeManager manager)
{
    List<Employee> employees = manager.GetEmployees();
    List<Employee> available = employees.FindAll(employee => !employee.IsEmployed);
    ShowEmployees(available);
    Console.WriteLine("0. Dodaj nowego pracownika");
    int? selectedId = ReadChoice("Wybierz ID pracownika", [.. available.Select(employee => employee.Id), 0]);
    if (selectedId == null)
        return;

    Employee? newEmployee = null;
    if (selectedId == 0)
    {
        string? firstName = ReadText("Imie");
        string? lastName = ReadText("Nazwisko");
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            Console.WriteLine("Imie i nazwisko sa wymagane.");
            return;
        }

        int newId = employees.Select(employee => employee.Id).DefaultIfEmpty().Max() + 1;
        newEmployee = new Employee(newId, firstName, lastName);
    }

    string? position = ReadText("Stanowisko");
    if (string.IsNullOrWhiteSpace(position) || !decimal.TryParse(ReadText("Pensja"), out decimal salary) || salary <= 0m)
    {
        Console.WriteLine("Podaj stanowisko i dodatnia pensje.");
        return;
    }

    int employmentId = employees.SelectMany(employee => employee.EmploymentHistory)
        .Select(employment => employment.Id).DefaultIfEmpty().Max() + 1;
    bool added = newEmployee == null || manager.AddEmployee(newEmployee);
    int employeeId = newEmployee?.Id ?? selectedId.Value;
    Console.WriteLine(added && manager.HireEmployee(employmentId, employeeId, cinema.Id, position, salary, DateTime.Today)
       
        ? $"Zatrudniono pracownika o ID {employeeId}."
        : "Nie udalo sie zatrudnic pracownika.");
}

static bool RunRepertoireMenu(Cinema cinema, CinemaNetwork network, MovieManager movies,
    ScreeningManager screenings, ref int nextTicketId)
{
    while (true)
    {
        Console.WriteLine($"\nRepertuar i bilety | {cinema.Name}");
        Console.WriteLine("1. Pokaz repertuar\n2. Dodaj film z licencja\n3. Zaplanuj seans\n4. Kup bilet\n5. Wroc do menu kina\n6. Wroc do wyboru kin");
        int? operation = ReadChoice("Wybierz operacje", [1, 2, 3, 4, 5, 6]);
        if (operation is null or 5 or 6)
            return operation == 6;

        switch (operation)
        {
            case 1:
                ShowScreenings(cinema.Rooms.SelectMany(room => room.Screenings));
                break;
            case 2:
                ReadMovie(movies);
                break;
            case 3:
                ScheduleScreening(cinema, network, movies, screenings);
                break;
            case 4:
                if (RunTicketPurchase(cinema, screenings, nextTicketId))
                    nextTicketId++;
                break;
        }
    }
}

static void ReadMovie(MovieManager movies)
{
    string? title = ReadText("Tytul");
    string? genre = ReadText("Gatunek");
    if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(genre) ||
        !int.TryParse(ReadText("Czas trwania w minutach"), out int duration) || duration <= 0 ||
        !int.TryParse(ReadText("Minimalny wiek (0 = bez ograniczen)"), out int minimumAge) || minimumAge < 0 ||
        !decimal.TryParse(ReadText("Koszt licencji"), out decimal cost) || cost < 0m ||
        !TryReadDate("Poczatek licencji (rrrr-MM-dd)", "yyyy-MM-dd", out DateTime from) ||
        !TryReadDate("Koniec licencji (rrrr-MM-dd)", "yyyy-MM-dd", out DateTime to) || to < from)
    {
        Console.WriteLine("Dane filmu lub licencji sa niepoprawne.");
        return;
    }

    int id = movies.GetMovies().Select(movie => movie.Id).DefaultIfEmpty().Max() + 1;
    Movie movie = new Movie(id, title, genre, duration, minimumAge, cost, from, to);
    Console.WriteLine(movies.AddMovieWithLicense(movie) ? $"Dodano film z licencja. ID filmu: {id}." : "Nie udalo sie dodac filmu.");
}

static void ScheduleScreening(Cinema cinema, CinemaNetwork network, MovieManager movies, ScreeningManager screenings)
{
    List<Movie> films = movies.GetMovies();
    List<ScreeningRoom> rooms = cinema.Rooms;
    if (films.Count == 0 || rooms.Count == 0)
    {
        Console.WriteLine("Do zaplanowania seansu potrzebujesz filmu z licencja i sali.");
        return;
    }

    foreach (Movie film in films)
        Console.WriteLine($"ID filmu: {film.Id} | {film.Title} | licencja: {film.LicenseValidFrom:d} - {film.LicenseValidTo:d}");
    int? filmId = ReadChoice("Wybierz film po ID (0 = wroc)", [.. films.Select(film => film.Id), 0]);
    if (filmId is null or 0)
        return;

    foreach (ScreeningRoom room in rooms)
        Console.WriteLine($"ID sali: {room.Id} | {room.Name}");
    int? roomId = ReadChoice("Wybierz sale po ID (0 = wroc)", [.. rooms.Select(room => room.Id), 0]);
    if (roomId is null or 0)
        return;

    if (!TryReadDate("Termin (rrrr-MM-dd GG:mm)", "yyyy-MM-dd HH:mm", out DateTime start) ||
        !decimal.TryParse(ReadText("Cena biletu"), out decimal price) || price < 0m)
    {
        Console.WriteLine("Termin lub cena sa niepoprawne.");
        return;
    }

    int screeningId = network.GetCinemas().SelectMany(item => item.Rooms)
        .SelectMany(room => room.Screenings).Select(item => item.Id).DefaultIfEmpty().Max() + 1;
    bool added = screenings.AddScreening(screeningId, cinema.Id, roomId.Value, filmId.Value, start, price);
    Console.WriteLine(added ? $"Zaplanowano seans. ID seansu: {screeningId}."
        : "Nie mozna zaplanowac seansu. Sprawdz okres licencji i repertuar sali.");
}

static string? ReadText(string question)
{
    Console.Write($"{question}: ");
    return Console.ReadLine()?.Trim();
}

static bool TryReadDate(string question, string format, out DateTime value) =>
    DateTime.TryParseExact(ReadText(question), format, CultureInfo.InvariantCulture, DateTimeStyles.None, out value);

static bool RunTicketPurchase(Cinema selectedCinema, ScreeningManager screenings, int ticketId)
{
    List<Screening> availableScreenings = selectedCinema.Rooms
        .SelectMany(room => room.Screenings)
        .Where(screening => screening.GetAvailableSeatCount() > 0)
        .ToList();
    ShowScreenings(availableScreenings);
    int? screeningId = ReadChoice("Wybierz seans po ID (0 = wroc)", [.. availableScreenings.Select(screening => screening.Id), 0]);
    if (screeningId is null or 0)
        return false;

    Screening selected = availableScreenings.First(screening => screening.Id == screeningId);
    int? row = ReadChoice("Wybierz wolny rzad (0 = wroc)", [.. selected.GetAvailableRows(), 0]);
    if (row is null or 0)
        return false;

    int? seat = ReadChoice($"Wybierz wolne miejsce w rzedzie {row} (0 = wroc)", [.. selected.GetAvailableSeatsInRow(row.Value), 0]);
    if (seat is null or 0)
        return false;

    Customer? buyer = selectedCinema.Customers.FirstOrDefault();
    if (buyer == null)
    {
        Console.WriteLine("W tym kinie nie ma zarejestrowanego klienta.");
        return false;
    }

    Ticket? ticket = screenings.SellTicket(ticketId, selected.Id, buyer.Id, row.Value, seat.Value);
    Console.WriteLine(ticket == null
        ? "Nie udalo sie kupic biletu."
        : $"Kupiono bilet nr {ticket.Id} dla {buyer.FirstName}. Rzad {ticket.Row}, miejsce {ticket.SeatNumber}, cena {ticket.Price:0.00} zl.");
    return ticket != null;
}

static void ShowScreenings(IEnumerable<Screening> screenings)
{
    foreach (Screening screening in screenings)
        Console.WriteLine($"ID seansu: {screening.Id} | {screening.Movie.Title} | {screening.StartTime:g} | {screening.Room.Name} | wolne miejsca: {screening.GetAvailableSeatCount()}");
}

static int? ReadChoice(string question, List<int> options)
{
    while (true)
    {
        Console.Write($"{question} ({string.Join(", ", options)}): ");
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
