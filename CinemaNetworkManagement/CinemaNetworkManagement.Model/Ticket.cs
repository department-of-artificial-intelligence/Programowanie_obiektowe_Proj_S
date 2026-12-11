namespace CinemaNetworkManagement.Model;

public class Ticket
{
    public int Id { get; }
    public Customer Customer { get; }
    public Screening Screening { get; }
    public int Row { get; }
    public int SeatNumber { get; }
    public decimal DiscountPercent { get; }
    public DateTime? PurchasedAt { get; private set; }
    public decimal Price { get; private set; }
    public bool IsCancelled { get; private set; }
    public bool IsSold => PurchasedAt.HasValue;

    public Ticket(int id, Customer customer, Screening screening, int row, int seatNumber, decimal discountPercent = 0m)
    {
        if (discountPercent < 0m || discountPercent > 100m)
            throw new ArgumentOutOfRangeException(nameof(discountPercent), "Znizka musi byc w zakresie od 0 do 100 procent.");

        Id = id;
        Customer = customer;
        Screening = screening;
        Row = row;
        SeatNumber = seatNumber;
        DiscountPercent = discountPercent;
    }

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

    public decimal CalculatePrice() => Screening.BasePrice * (1m - DiscountPercent / 100m);
}
