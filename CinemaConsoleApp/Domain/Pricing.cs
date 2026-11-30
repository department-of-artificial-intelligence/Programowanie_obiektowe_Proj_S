namespace CinemaNetwork.Domain;

public readonly record struct PricingContext(
    decimal BasePrice,
    SeatType SeatType,
    ScreeningFormat Format,
    DateTime StartTimeUtc);

public interface ITicketPricingStrategy
{
    decimal CalculatePrice(PricingContext context);
}

public sealed class StandardCinemaPricingStrategy : ITicketPricingStrategy
{
    public decimal CalculatePrice(PricingContext context)
    {
        decimal price = context.BasePrice;

        price *= context.Format switch
        {
            ScreeningFormat.Imax => 1.30m,
            ScreeningFormat.D3 => 1.15m,
            _ => 1.00m
        };

        price *= context.SeatType switch
        {
            SeatType.Vip => 1.25m,
            SeatType.Disabled => 0.80m,
            _ => 1.00m
        };

        if (context.StartTimeUtc.Hour < 12)
        {
            price *= 0.85m;
        }

        return decimal.Round(price, 2, MidpointRounding.AwayFromZero);
    }
}