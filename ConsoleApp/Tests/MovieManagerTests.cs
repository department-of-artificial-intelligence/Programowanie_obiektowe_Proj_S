using CinemaNetworkManagement.Dal;
using CinemaNetworkManagement.Logic;
using CinemaNetworkManagement.Model;
using Xunit;

namespace CinemaNetworkManagement.Tests;

public class MovieManagerTests
{
    [Fact]
    public void MovieWithReversedLicenseDatesIsNotSaved()
    {
        InMemorySource source = new InMemorySource();
        MovieManager movies = new MovieManager(source);
        DateTime day = new DateTime(2026, 12, 1);
        Movie movie = new Movie(1, "Film", "Dramat", 120, 0, 250m, day.AddDays(1), day);

        Assert.False(movies.AddMovieWithLicense(movie));
        Assert.Empty(source.AllMovies());
    }

    [Fact]
    public void ScreeningCanEndAtMidnightAfterLastLicenseDay()
    {
        DateTime day = new DateTime(2026, 12, 1);
        Movie movie = new Movie(1, "Film", "Dramat", 120, 0, 250m, day, day);
        DateTime midnight = day.AddDays(1);

        Assert.True(movie.LicenseCovers(day.AddHours(22), midnight));
        Assert.False(movie.LicenseCovers(day.AddHours(22), midnight.AddMinutes(1)));
    }
}
