namespace CinemaNetworkManagement.Model;

public abstract class Ticket
{
    public int Id { get; private set; }
    public int SeatPoolId { get; private set; }
    public SeatPool SeatPool { get; private set; } = null!;
    public int Row { get; private set; }
    public int SeatNumber { get; private set; }
    public DateTime? PurchasedAt { get; private set; }
    public decimal Price { get; private set; }
    public bool IsCancelled { get; private set; }
    public bool IsSold => PurchasedAt.HasValue;

    protected Ticket() { }

    protected Ticket(int id, SeatPool seatPool, int row, int seatNumber)
    {
        Id = id;
        SeatPoolId = seatPool.Id;
        SeatPool = seatPool;
        Row = row;
        SeatNumber = seatNumber;
    }

    public abstract decimal CalculatePrice();

    internal bool Sell()
    {
        if (IsSold || IsCancelled)
            return false;

        Price = CalculatePrice();
        PurchasedAt = DateTime.Now;
        return true;
    }

    internal bool Cancel()
    {
        if (!IsSold || IsCancelled)
            return false;

        IsCancelled = true;
        return true;
    }
}
