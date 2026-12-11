namespace CinemaNetworkManagement.Model;

public class Screening
{
    private readonly List<Ticket> _tickets = new List<Ticket>();
    public int Id { get; }
    public Movie Movie { get; }
    public ScreeningRoom Room { get; }
    public DateTime StartTime { get; }
    public decimal BasePrice { get; }
    public bool IsCancelled { get; private set; }
    public DateTime EndTime => StartTime.AddMinutes(Movie.DurationMinutes);
    public List<Ticket> Tickets => new List<Ticket>(_tickets);

    public Screening(int id, Movie movie, ScreeningRoom room, DateTime startTime, decimal basePrice)
    {
        Id = id;
        Movie = movie;
        Room = room;
        StartTime = startTime;
        BasePrice = basePrice;
    }

    // Zajetosc wynika z aktywnych biletow tego seansu.
    public bool IsSeatAvailable(int row, int seatNumber) =>
        !IsCancelled && Room.Cinema.IsActive && Room.ContainsSeat(row, seatNumber) &&
        !_tickets.Exists(ticket => ticket.Row == row && ticket.SeatNumber == seatNumber && !ticket.IsCancelled);

    public int GetAvailableSeatCount() => IsCancelled || !Room.Cinema.IsActive
        ? 0
        : Room.Capacity - _tickets.Count(ticket => !ticket.IsCancelled);

    public bool SellTicket(Ticket ticket)
    {
        if (ticket.Screening != this || ticket.Id <= 0 || !Room.Cinema.Customers.Contains(ticket.Customer) ||
            _tickets.Exists(existing => existing.Id == ticket.Id) ||
            !IsSeatAvailable(ticket.Row, ticket.SeatNumber) || !ticket.Sell())
            return false;

        _tickets.Add(ticket);
        return true;
    }

    public bool CancelTicket(int ticketId) => _tickets.Find(ticket => ticket.Id == ticketId)?.Cancel() == true;

    public bool Cancel()
    {
        if (IsCancelled)
            return false;

        IsCancelled = true;
        foreach (Ticket ticket in _tickets)
            ticket.Cancel();

        return true;
    }
}
