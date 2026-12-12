namespace CinemaNetworkManagement.Model;

public class RegularTicket : Ticket
{
    public const decimal Fare = 40m;

    private RegularTicket() { }

    public RegularTicket(int id, SeatPool seatPool, int row, int seatNumber)
        : base(id, seatPool, row, seatNumber) { }

    public override decimal CalculatePrice() => Fare;
}
