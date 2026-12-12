namespace CinemaNetworkManagement.Model;

public class ReducedTicket : Ticket
{
    public const decimal Fare = 25m;

    private ReducedTicket() { }

    public ReducedTicket(int id, SeatPool seatPool, int row, int seatNumber)
        : base(id, seatPool, row, seatNumber) { }

    public override decimal CalculatePrice() => Fare;
}
