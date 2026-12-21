using Model;

namespace Services.Extensions;

public static class ReservationExtensions
{
    // The one place that knows what "overlap" means: each range starts before the other ends.
    // Back-to-back reservations (one ends exactly when the next starts) do not overlap.
    public static IQueryable<Reservation> Overlapping(
        this IQueryable<Reservation> reservations, DateTime start, DateTime end) =>
        reservations.Where(r => r.Start < end && start < r.End);
}
