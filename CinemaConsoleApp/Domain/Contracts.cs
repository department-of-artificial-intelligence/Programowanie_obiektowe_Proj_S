namespace CinemaNetwork.Domain;

public sealed record ScreeningFilter(
    int? CinemaId,
    DateTime? FromUtc,
    DateTime? ToUtc,
    ScreeningFormat? Format);

public sealed record ScreeningSummaryDto(
    int Id,
    string MovieTitle,
    string CinemaName,
    string HallName,
    DateTime StartTime,
    ScreeningFormat Format,
    decimal BasePrice);

public sealed record SeatAvailabilityDto(
    int SeatId,
    int Row,
    int SeatNumber,
    SeatType Type,
    bool IsAvailable);

public sealed record BookTicketRequest(
    int ScreeningId,
    int SeatId,
    string CustomerEmail);

public sealed record BookingOutcome(
    bool Success,
    string Message,
    int? TicketId);

public interface IScreeningQueryService
{
    Task<IReadOnlyList<ScreeningSummaryDto>> SearchAsync(
        ScreeningFilter filter,
        CancellationToken ct = default);

    Task<IReadOnlyList<SeatAvailabilityDto>> GetSeatMapAsync(
        int screeningId,
        CancellationToken ct = default);
}

public interface ITicketBookingService
{
    Task<BookingOutcome> BookTicketAsync(
        BookTicketRequest request,
        CancellationToken ct = default);
}

public interface ICatalogAdministrationService
{
    Task<int> AddMovieAsync(
        Movie movie,
        CancellationToken ct = default);

    Task<bool> TryScheduleScreeningAsync(
        Screening screening,
        CancellationToken ct = default);
}