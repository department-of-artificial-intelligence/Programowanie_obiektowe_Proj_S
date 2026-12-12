namespace CinemaNetworkManagement.Model;

public class SeatPool
{
    private readonly List<Ticket> _tickets = new List<Ticket>();
    public int Id { get; private set; }
    public int MovieId { get; private set; }
    public Movie Movie { get; private set; } = null!;
    public int RoomId { get; private set; }
    public ScreeningRoom Room { get; private set; } = null!;
    public bool IsOpen { get; private set; }
    public List<Ticket> Tickets => new List<Ticket>(_tickets);

    private bool IsOpenForSale => IsOpen && Room.Cinema.IsActive;

    private SeatPool() { }

    public SeatPool(int id, Movie movie, ScreeningRoom room)
    {
        Id = id;
        MovieId = movie.Id;
        Movie = movie;
        RoomId = room.Id;
        Room = room;
        IsOpen = true;
    }

    public bool IsSeatAvailable(int row, int seatNumber) =>
        IsOpenForSale && Room.ContainsSeat(row, seatNumber) &&
        !_tickets.Exists(ticket => ticket.Row == row && ticket.SeatNumber == seatNumber && !ticket.IsCancelled);

    public int GetAvailableSeatCount() => IsOpenForSale
        ? Room.Capacity - _tickets.Count(ticket => !ticket.IsCancelled)
        : 0;

    public bool SellTicket(Ticket ticket)
    {
        if (ticket.SeatPool != this || ticket.Id <= 0 ||
            _tickets.Exists(existing => existing.Id == ticket.Id) ||
            !IsSeatAvailable(ticket.Row, ticket.SeatNumber) || !ticket.Sell())
            return false;

        _tickets.Add(ticket);
        return true;
    }

    public bool CancelTicket(int ticketId) => _tickets.Find(ticket => ticket.Id == ticketId)?.Cancel() == true;
}
