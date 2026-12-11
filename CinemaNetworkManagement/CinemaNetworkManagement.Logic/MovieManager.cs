using CinemaNetworkManagement.Model;

namespace CinemaNetworkManagement.Logic;

public class MovieManager
{
    private readonly IMoviesSource _movies;

    public MovieManager(IMoviesSource movies)
    {
        _movies = movies;
    }

    public List<Movie> GetMovies() => _movies.AllMovies();

    public bool AddMovieWithLicense(Movie movie) =>
        movie.Id > 0 && !string.IsNullOrWhiteSpace(movie.Title) && !string.IsNullOrWhiteSpace(movie.Genre) &&
        movie.DurationMinutes > 0 && movie.MinimumAge >= 0 && movie.LicenseCost >= 0m &&
        movie.LicenseValidFrom <= movie.LicenseValidTo && _movies.AddMovie(movie);
}
