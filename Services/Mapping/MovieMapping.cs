using DAL;
using Model;
using Model.Enums;
using Services.DTO.Movies;
using Services.Extensions;

namespace Services.Mapping
{
    internal static class MovieMapping
    {
        public static IQueryable<MovieDto> ToMovieDtos(this IQueryable<Movie> source, AppDbContext db, int? userId)
        {
            var available = db.Movies.AvailableTo(db, userId);
            return source.Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Producer = m.Producer,
                Director = m.Director,
                YearOfRelease = m.YearOfRelease,
                Categories = m.Categories
                    .Select(mc => mc.Category)
                    .ToList(),
                Actors = m.Actors.OrderBy(ma => ma.Id).Select(ma => new MovieActorDto
                {
                    ActorId = ma.ActorId,
                    FirstName = ma.Actor.FirstName,
                    LastName = ma.Actor.LastName,
                    CharacterName = ma.CharacterName
                }).ToList(),
                AwardCount = m.AwardCount,
                TrailerUrl = m.TrailerUrl,
                IsActiveInCatalog = m.IsActiveInCatalog,
                IsAvailable = available.Any(a => a.Id == m.Id),
                RentalCount = db.Rentals.Count(r => r.MovieId == m.Id),
                ReviewerGrade = db.Posts.Where(p => p.MovieId == m.Id
                    && p.ModerationStatus == ModerationStatus.Accepted && p.Grade != null
                    && db.UserRoles.Any(ur => ur.UserId == p.AuthorId && ur.Role == UserRole.Reviewer))
                    .Average(p => (double?)p.Grade)
            });
        }
    }
}
