using DAL;
using Model;

namespace Services.Extensions
{
    internal static class MovieExtensions
    {
        public static IQueryable<Movie> AvailableTo(this IQueryable<Movie> movies, AppDbContext db, int? userId)
        {
            return movies.Where(m => m.IsActiveInCatalog
                && !db.Rentals.Any(r => r.MovieId == m.Id && r.ReturnedAt == null)
                && (!db.RentalQueue.Any(q => q.MovieId == m.Id)
                    || db.RentalQueue.Where(q => q.MovieId == m.Id).OrderBy(q => q.Id)
                        .Select(q => (int?)q.UserId).FirstOrDefault() == userId));
        }
    }
}
