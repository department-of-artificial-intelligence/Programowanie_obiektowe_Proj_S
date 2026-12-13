using System.Data;
using DAL;
using Microsoft.EntityFrameworkCore;
using Model;
using Services.DTO.Rentals;
using Services.Exceptions;
using Services.Extensions;
using Services.Interfaces;

namespace Services.Services
{
    public class RentalService : IRentalService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        private readonly IAuthService _authService;

        public RentalService(IDbContextFactory<AppDbContext> contextFactory, IAuthService authService)
        {
            _contextFactory = contextFactory;
            _authService = authService;
        }

        public async Task<List<RentalDto>> HistoryAsync()
        {
            int userId = _authService.SignedIn().Id;
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Rentals.Where(r => r.UserId == userId)
                .OrderBy(r => r.ReturnedAt != null).ThenByDescending(r => r.Id)
                .Select(r => new RentalDto
                {
                    Id = r.Id,
                    MovieId = r.MovieId,
                    Title = r.Movie.Title,
                    Start = r.RentalDate,
                    Due = r.DueDate,
                    Returned = r.ReturnedAt
                })
                .ToListAsync();
        }

        public async Task<List<QueueDto>> QueueAsync()
        {
            int userId = _authService.SignedIn().Id;
            await using var context = await _contextFactory.CreateDbContextAsync();
            var available = context.Movies.AvailableTo(context, userId);
            return await context.RentalQueue.Where(q => q.UserId == userId).OrderBy(q => q.Id)
                .Select(q => new QueueDto
                {
                    MovieId = q.MovieId,
                    Title = q.Movie.Title,
                    Position = 1 + context.RentalQueue.Count(x => x.MovieId == q.MovieId && x.Id < q.Id),
                    Ready = available.Any(m => m.Id == q.MovieId)
                })
                .ToListAsync();
        }

        public async Task<DateTime> RentAsync(int movieId)
        {
            int userId = _authService.SignedIn().Id;
            await using var context = await _contextFactory.CreateDbContextAsync();
            await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            if (!await context.Movies.AvailableTo(context, userId).AnyAsync(m => m.Id == movieId))
            {
                throw new BusinessException("Film jest niedostępny lub inna osoba ma pierwszeństwo.");
            }

            var place = await context.RentalQueue.SingleOrDefaultAsync(q => q.MovieId == movieId && q.UserId == userId);
            if (place != null)
            {
                context.RentalQueue.Remove(place);
            }

            var today = DateTime.Today;
            var due = today.AddDays(Rental.LoanDays);
            context.Rentals.Add(new Rental
            {
                UserId = userId,
                MovieId = movieId,
                RentalDate = today,
                DueDate = due
            });
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return due;
        }

        public async Task ReturnAsync(int rentalId)
        {
            int userId = _authService.SignedIn().Id;
            await using var context = await _contextFactory.CreateDbContextAsync();
            int updated = await context.Rentals
                .Where(r => r.Id == rentalId && r.UserId == userId && r.ReturnedAt == null)
                .ExecuteUpdateAsync(setters => setters.SetProperty(r => r.ReturnedAt, DateTime.Now));
            if (updated != 1)
            {
                throw new BusinessException("Nie znaleziono takiego aktywnego wypożyczenia na Twoim koncie.");
            }
        }

        public async Task<int> JoinQueueAsync(int movieId)
        {
            int userId = _authService.SignedIn().Id;
            await using var context = await _contextFactory.CreateDbContextAsync();
            await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            if (!await context.Movies.AnyAsync(m => m.Id == movieId && m.IsActiveInCatalog))
            {
                throw new BusinessException("Filmu nie ma w katalogu.");
            }

            var queue = context.RentalQueue.Where(q => q.MovieId == movieId);
            if (await queue.AnyAsync(q => q.UserId == userId))
            {
                throw new BusinessException("Jesteś już w tej kolejce.");
            }

            var holder = await context.Rentals.Where(r => r.MovieId == movieId && r.ReturnedAt == null)
                .Select(r => (int?)r.UserId).SingleOrDefaultAsync();
            if (holder == userId)
            {
                throw new BusinessException("Masz już ten film.");
            }
            int position = 1 + await queue.CountAsync();
            if (holder == null && position == 1)
            {
                throw new BusinessException("Film jest dostępny. Wybierz wypożyczenie.");
            }

            context.RentalQueue.Add(new QueueEntry
            {
                MovieId = movieId,
                UserId = userId
            });
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return position;
        }

        public async Task LeaveQueueAsync(int movieId)
        {
            int userId = _authService.SignedIn().Id;
            await using var context = await _contextFactory.CreateDbContextAsync();
            if (await context.RentalQueue.Where(q => q.MovieId == movieId && q.UserId == userId).ExecuteDeleteAsync() == 0)
            {
                throw new BusinessException("Nie ma Cię w kolejce po ten film.");
            }
        }
    }
}
