namespace CinemaNetwork.Domain;

public sealed class Cinema
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public ICollection<Hall> Halls { get; set; } = new List<Hall>();
}

public sealed class Hall
{
    public int Id { get; set; }
    public int CinemaId { get; set; }
    public string Name { get; set; } = string.Empty;

    public Cinema Cinema { get; set; } = null!;
    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    public ICollection<Screening> Screenings { get; set; } = new List<Screening>();
}

public sealed class Seat
{
    public int Id { get; set; }
    public int HallId { get; set; }
    public int Row { get; set; }
    public int SeatNumber { get; set; }
    public SeatType Type { get; set; }

    public Hall Hall { get; set; } = null!;
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}

public sealed class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public int AgeRating { get; set; }
    public double CriticsRating { get; set; }
    public string? PosterUrl { get; set; }
    public string? TrailerUrl { get; set; }

    public ICollection<Screening> Screenings { get; set; } = new List<Screening>();
}

public sealed class Screening
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int HallId { get; set; }
    public DateTime StartTime { get; set; }
    public ScreeningFormat Format { get; set; }
    public decimal BasePrice { get; set; }

    public Movie Movie { get; set; } = null!;
    public Hall Hall { get; set; } = null!;
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}

public sealed class Ticket
{
    public int Id { get; set; }
    public int ScreeningId { get; set; }
    public int SeatId { get; set; }
    public string CustomerEmail { get; set; } = string.Empty;
    public decimal FinalPrice { get; set; }
    public TicketStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public Screening Screening { get; set; } = null!;
    public Seat Seat { get; set; } = null!;
}