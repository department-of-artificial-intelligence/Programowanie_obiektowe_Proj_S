namespace CinemaNetwork.Domain;

public enum SeatType
{
    Standard,
    Vip,
    Disabled
}

public enum ScreeningFormat
{
    Standard,
    D3,
    Imax,
    Dubbed,
    Subbed
}

public enum TicketStatus
{
    Reserved,
    Booked,
    PaidFor,
    Cancelled
}