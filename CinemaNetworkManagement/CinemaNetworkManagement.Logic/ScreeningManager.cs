using CinemaNetworkManagement.Model;

namespace CinemaNetworkManagement.Logic;

public class ScreeningManager
{
    private readonly ICinemasSource _cinemas;
    private readonly IMoviesSource _movies;

    public ScreeningManager(ICinemasSource cinemas, IMoviesSource movies)
    {
        _cinemas = cinemas;
        _movies = movies;
    }

    public bool AddScreening(int screeningId, int cinemaId, int roomId, int movieId,
        DateTime startTime, decimal basePrice)
    {
        if (screeningId <= 0 || basePrice < 0)
            return false;

        List<ScreeningRoom> rooms = GetRooms();
        ScreeningRoom? room = rooms.Find(item => item.Id == roomId &&
            item.Cinema.Id == cinemaId && item.Cinema.IsActive);
        if (room == null || rooms.Any(item => item.Screenings.Exists(screening => screening.Id == screeningId)))
            return false;

        Movie? movie = _movies.AllMovies().Find(item => item.Id == movieId);
        if (movie == null || movie.DurationMinutes <= 0 ||
            startTime > DateTime.MaxValue.AddMinutes(-movie.DurationMinutes))
            return false;

        Screening screening = new Screening(screeningId, movie, room, startTime, basePrice);
        return movie.LicenseCovers(startTime, screening.EndTime) &&
            room.AddScreening(screening) && _cinemas.UpdateCinema(room.Cinema);
    }

    public bool CancelScreening(int screeningId)
    {
        Screening? screening = GetScreenings().Find(item => item.Id == screeningId);
        return screening != null && screening.Cancel() && _cinemas.UpdateCinema(screening.Room.Cinema);
    }

    public Ticket? SellTicket(int ticketId, int screeningId, int customerId, int row, int seatNumber,
        decimal discountPercent = 0m)
    {
        List<Screening> screenings = GetScreenings();
        Screening? screening = screenings.Find(item => item.Id == screeningId);
        if (screening == null || ticketId <= 0 || discountPercent < 0 || discountPercent > 100 ||
            screenings.Any(item => item.Tickets.Exists(ticket => ticket.Id == ticketId)))
            return null;

        Cinema cinema = screening.Room.Cinema;
        Customer? customer = cinema.Customers.Find(item => item.Id == customerId);
        if (customer == null)
            return null;

        Ticket ticket = new Ticket(ticketId, customer, screening, row, seatNumber, discountPercent);
        return screening.SellTicket(ticket) && _cinemas.UpdateCinema(cinema) ? ticket : null;
    }

    public bool CancelTicket(int screeningId, int ticketId)
    {
        Screening? screening = GetScreenings().Find(item => item.Id == screeningId);
        return screening != null && screening.CancelTicket(ticketId) && _cinemas.UpdateCinema(screening.Room.Cinema);
    }

    private List<Screening> GetScreenings() => GetRooms().SelectMany(room => room.Screenings).ToList();

    private List<ScreeningRoom> GetRooms() => _cinemas.AllCinemas().SelectMany(cinema => cinema.Rooms).ToList();
}

