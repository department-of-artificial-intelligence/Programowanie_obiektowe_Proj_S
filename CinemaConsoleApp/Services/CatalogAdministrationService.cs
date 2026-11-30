using CinemaNetwork.Domain;
using CinemaNetwork.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CinemaNetwork.Services;

public sealed class CatalogAdministrationService : ICatalogAdministrationService
{
    private readonly CinemaDbContext _context;

    public CatalogAdministrationService(CinemaDbContext context)
    {
        _context = context;
    }

    public async Task<int> AddMovieAsync(Movie movie, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(movie);

        if (string.IsNullOrWhiteSpace(movie.Title))
            throw new ArgumentException("Tytuł filmu jest wymagany.", nameof(movie));

        if (movie.DurationMinutes <= 0)
            throw new ArgumentException("Czas trwania filmu musi być większy od zera.", nameof(movie));

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync(ct);
        return movie.Id;
    }

    public async Task<bool> TryScheduleScreeningAsync(Screening screening, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(screening);

        if (screening.BasePrice < 0)
            throw new ArgumentOutOfRangeException(nameof(screening.BasePrice), "Cena bazowa nie może być ujemna.");

        var movieDuration = await _context.Movies
            .AsNoTracking()
            .Where(m => m.Id == screening.MovieId)
            .Select(m => (int?)m.DurationMinutes)
            .FirstOrDefaultAsync(ct);

        if (movieDuration is null)
            return false;

        var hallExists = await _context.Halls
            .AsNoTracking()
            .AnyAsync(h => h.Id == screening.HallId, ct);

        if (!hallExists)
            return false;

        var proposedStart = screening.StartTime;
        var proposedEnd = proposedStart.AddMinutes(movieDuration.Value);

        bool hasOverlap = await _context.Screenings
            .AsNoTracking()
            .Where(s => s.HallId == screening.HallId)
            .AnyAsync(s =>
                s.StartTime < proposedEnd &&
                s.StartTime.AddMinutes(s.Movie.DurationMinutes) > proposedStart, ct);

        if (hasOverlap)
            return false;

        _context.Screenings.Add(screening);
        await _context.SaveChangesAsync(ct);
        return true;
    }
}