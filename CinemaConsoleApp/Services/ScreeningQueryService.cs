using CinemaNetwork.Domain;
using CinemaNetwork.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CinemaNetwork.Services;

public sealed class ScreeningQueryService : IScreeningQueryService
{
    private readonly CinemaDbContext _context;

    public ScreeningQueryService(CinemaDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ScreeningSummaryDto>> SearchAsync(
        ScreeningFilter filter,
        CancellationToken ct = default)
    {
        IQueryable<Screening> query = _context.Screenings.AsNoTracking();

        if (filter.CinemaId.HasValue)
            query = query.Where(s => s.Hall.CinemaId == filter.CinemaId.Value);

        if (filter.FromUtc.HasValue)
            query = query.Where(s => s.StartTime >= filter.FromUtc.Value);

        if (filter.ToUtc.HasValue)
            query = query.Where(s => s.StartTime <= filter.ToUtc.Value);

        if (filter.Format.HasValue)
            query = query.Where(s => s.Format == filter.Format.Value);

        return await query
            .OrderBy(s => s.StartTime)
            .Select(s => new ScreeningSummaryDto(
                s.Id,
                s.Movie.Title,
                s.Hall.Cinema.Name,
                s.Hall.Name,
                s.StartTime,
                s.Format,
                s.BasePrice))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<SeatAvailabilityDto>> GetSeatMapAsync(
        int screeningId,
        CancellationToken ct = default)
    {
        var hallId = await _context.Screenings
            .AsNoTracking()
            .Where(s => s.Id == screeningId)
            .Select(s => (int?)s.HallId)
            .FirstOrDefaultAsync(ct);

        if (hallId is null)
            return Array.Empty<SeatAvailabilityDto>();

        return await _context.Seats
            .AsNoTracking()
            .Where(seat => seat.HallId == hallId.Value)
            .OrderBy(seat => seat.Row)
            .ThenBy(seat => seat.SeatNumber)
            .Select(seat => new SeatAvailabilityDto(
                seat.Id,
                seat.Row,
                seat.SeatNumber,
                seat.Type,
                seat.Type != SeatType.Disabled &&
                !_context.Tickets.Any(t =>
                    t.ScreeningId == screeningId &&
                    t.SeatId == seat.Id &&
                    t.Status != TicketStatus.Cancelled)))
            .ToListAsync(ct);
    }
}