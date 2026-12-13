using DAL;
using Microsoft.EntityFrameworkCore;
using Model;
using Model.Enums;
using Services.DTO.Movies;
using Services.Exceptions;
using Services.Extensions;
using Services.Interfaces;
using Services.Mapping;

namespace Services.Services
{
    public class MovieService : IMovieService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        private readonly IAuthService _authService;

        public MovieService(IDbContextFactory<AppDbContext> contextFactory, IAuthService authService)
        {
            _contextFactory = contextFactory;
            _authService = authService;
        }

        public Task<List<MovieDto>> GetMoviesAsync()
        {
            return SearchMoviesAsync("", null, false);
        }

        public async Task<List<MovieDto>> SearchMoviesAsync(string query, Category? category, bool availableOnly)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var movies = context.Movies.AsNoTracking().Where(m => m.IsActiveInCatalog);
            var term = query.Trim().ToLowerInvariant();
            if (term.Length > 0)
            {
                movies = movies.Where(m => m.Title.ToLower().Contains(term)
                    || m.Director.ToLower().Contains(term)
                    || m.Actors.Any(a => (a.Actor.FirstName + " " + a.Actor.LastName).ToLower().Contains(term)));
            }

            if (category.HasValue)
            {
                movies = movies.Where(m => m.Categories.Any(c => c.Category == category.Value));
            }

            if (availableOnly)
            {
                movies = movies.AvailableTo(context, _authService.CurrentUser?.Id);
            }

            return await Project(context, movies).ToListAsync();
        }

        private IQueryable<MovieDto> Project(AppDbContext context, IQueryable<Movie> movies)
        {
            return movies.AsNoTracking()
                .AsSplitQuery()
                .OrderBy(m => m.Title)
                .ThenBy(m => m.Id)
                .ToMovieDtos(context, _authService.CurrentUser?.Id);
        }

        public async Task<MovieDto?> GetMovieByIdAsync(int id)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await Project(context, context.Movies.Where(m => m.Id == id && m.IsActiveInCatalog))
                .SingleOrDefaultAsync();
        }

        public async Task<bool> IsMovieAvailableAsync(int id)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Movies.AvailableTo(context, _authService.CurrentUser?.Id).AnyAsync(m => m.Id == id);
        }

        public async Task<List<MovieDto>> GetAdminCatalogAsync()
        {
            _authService.RequireAdmin();
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await Project(context, context.Movies).ToListAsync();
        }

        public Task<int> AddMovieAsync(CreateMovieDto movie)
        {
            return SaveMovieAsync(movie, null);
        }

        public async Task UpdateMovieAsync(UpdateMovieDto movie)
        {
            await SaveMovieAsync(movie, movie.Id);
        }

        private async Task<int> SaveMovieAsync(CreateMovieDto dto, int? id)
        {
            _authService.RequireAdmin();
            if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Director)
                || string.IsNullOrWhiteSpace(dto.Producer))
            {
                throw new BusinessException("Podaj tytuł, reżysera i producenta.");
            }

            if (dto.YearOfRelease < 1888 || dto.YearOfRelease > DateTime.Today.Year + 5 || dto.AwardCount < 0)
            {
                throw new BusinessException("Niepoprawny rok premiery lub liczba nagród.");
            }

            if (dto.Categories.Count == 0 || dto.Categories.Any(c => !Enum.IsDefined(c)))
            {
                throw new BusinessException("Wybierz przynajmniej jedną kategorię.");
            }

            if (dto.TrailerUrl.Length > 0 && !IsTrailer(dto.TrailerUrl))
            {
                throw new BusinessException("Wklej link HTTPS do filmu w YouTube lub pozostaw puste pole.");
            }

            await using var context = await _contextFactory.CreateDbContextAsync();
            await using var transaction = await context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var title = dto.Title.Trim();
            if (await context.Movies.AnyAsync(m => m.Id != id && m.Title == title && m.YearOfRelease == dto.YearOfRelease))
            {
                throw new BusinessException("Film o tym tytule i roku premiery już istnieje.");
            }

            Movie movie;
            if (id.HasValue)
            {
                movie = await context.Movies.Include(m => m.Actors).Include(m => m.Categories)
                    .AsSplitQuery().SingleOrDefaultAsync(m => m.Id == id)
                    ?? throw new BusinessException("Nie znaleziono filmu.");
                context.MovieActors.RemoveRange(movie.Actors);
                context.MovieCategories.RemoveRange(movie.Categories);
                await context.SaveChangesAsync();
            }
            else
            {
                movie = new Movie
                {
                    Title = title,
                    Producer = dto.Producer,
                    Director = dto.Director
                };
                context.Movies.Add(movie);
            }

            movie.Title = title;
            movie.Director = dto.Director.Trim();
            movie.Producer = dto.Producer.Trim();
            movie.YearOfRelease = dto.YearOfRelease;
            movie.AwardCount = dto.AwardCount;
            movie.TrailerUrl = dto.TrailerUrl.Trim();
            foreach (var category in dto.Categories.Distinct())
            {
                context.MovieCategories.Add(new MovieCategory
                {
                    Movie = movie,
                    Category = category
                });
            }

            var actors = await context.Actors.ToListAsync();
            foreach (var credit in dto.Actors)
            {
                var first = credit.FirstName.Trim();
                var last = credit.LastName.Trim();
                if (first.Length == 0 || last.Length == 0)
                {
                    throw new BusinessException("Uzupełnij imię i nazwisko aktora.");
                }
                Actor? actor;
                if (credit.ActorId > 0)
                {
                    actor = actors.SingleOrDefault(a => a.Id == credit.ActorId);
                    if (actor == null)
                    {
                        throw new BusinessException("Brak aktora.");
                    }
                }
                else
                {
                    actor = actors.FirstOrDefault(a => a.FirstName.Equals(first, StringComparison.OrdinalIgnoreCase)
                        && a.LastName.Equals(last, StringComparison.OrdinalIgnoreCase));
                }

                if (actor == null)
                {
                    actor = new Actor
                    {
                        FirstName = first,
                        LastName = last
                    };
                    actors.Add(actor);
                    context.Actors.Add(actor);
                }

                context.MovieActors.Add(new MovieActor
                {
                    Movie = movie,
                    Actor = actor,
                    CharacterName = credit.CharacterName
                });
            }

            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return movie.Id;
        }

        public static bool IsTrailer(string url)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != "https")
            {
                return false;
            }

            return uri.Host == "www.youtube.com" || uri.Host == "youtube.com"
                || uri.Host == "youtu.be" || uri.Host == "m.youtube.com";
        }

        public async Task SetActiveAsync(int id, bool active)
        {
            _authService.RequireAdmin();
            await using var context = await _contextFactory.CreateDbContextAsync();
            await using var transaction = await context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var movie = await context.Movies.FindAsync(id) ?? throw new BusinessException("Nie znaleziono filmu.");
            if (!active && (await context.Rentals.AnyAsync(r => r.MovieId == id && r.ReturnedAt == null)
                || await context.RentalQueue.AnyAsync(q => q.MovieId == id)))
            {
                throw new BusinessException("Film jest wypożyczony lub ktoś czeka w kolejce.");
            }

            movie.IsActiveInCatalog = active;
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
    }
}
