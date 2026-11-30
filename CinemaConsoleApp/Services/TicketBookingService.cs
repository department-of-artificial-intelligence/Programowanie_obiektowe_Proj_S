using System.Net.Mail;
using CinemaNetwork.Domain;
using CinemaNetwork.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CinemaNetwork.Services;

public sealed class TicketBookingService : ITicketBookingService
{
    private readonly CinemaDbContext _context;
    private readonly ITicketPricingStrategy _pricingStrategy;

    public TicketBookingService(CinemaDbContext context, ITicketPricingStrategy pricingStrategy)
    {
        _context = context;
        _pricingStrategy = pricingStrategy;
    }

    public async Task<BookingOutcome> BookTicketAsync(
        BookTicketRequest request,
        CancellationToken ct = default)
    {
        if (!IsValidEmail(request.CustomerEmail))
            return new BookingOutcome(false, "Podaj poprawny adres e-mail.", null);

        var screeningInfo = await _context.Screenings
            .AsNoTracking()
            .Where(s => s.Id == request.ScreeningId)
            .Select(s => new { s.Id, s.HallId, s.BasePrice, s.Format, s.StartTime })
            .FirstOrDefaultAsync(ct);

        if (screeningInfo is null)
            return new BookingOutcome(false, "Wybrany seans nie istnieje.", null);

        var seat = await _context.Seats
            .AsNoTracking()
            .Where(s => s.Id == request.SeatId && s.HallId == screeningInfo.HallId)
            .Select(s => new { s.Id, s.Type })
            .FirstOrDefaultAsync(ct);

        if (seat is null)
            return new BookingOutcome(false, "Wybrane miejsce nie należy do sali tego seansu.", null);

        if (seat.Type == SeatType.Disabled)
            return new BookingOutcome(false, "To miejsce jest wyłączone ze sprzedaży.", null);

        var pricingContext = new PricingContext(
            screeningInfo.BasePrice,
            seat.Type,
            screeningInfo.Format,
            screeningInfo.StartTime);

        var ticket = new Ticket
        {
            ScreeningId = request.ScreeningId,
            SeatId = request.SeatId,
            CustomerEmail = request.CustomerEmail.Trim(),
            FinalPrice = _pricingStrategy.CalculatePrice(pricingContext),
            Status = TicketStatus.Reserved,
            CreatedAtUtc = DateTime.UtcNow
        };

        try
        {
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync(ct);
            return new BookingOutcome(true, "Bilet został zarezerwowany.", ticket.Id);
        }
        catch (DbUpdateException)
        {
            return new BookingOutcome(false, "Miejsce zostało już zajęte na ten seans.", null);
        }
    }

    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        return MailAddress.TryCreate(email.Trim(), out _);
    }
}