using CinemaNetworkManagement.Dal;
using CinemaNetworkManagement.DTO.DTOs;
using CinemaNetworkManagement.DTO.Results;
using CinemaNetworkManagement.Logic;
using CinemaNetworkManagement.Model;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CinemaNetworkManagement.Tests;

public class MovieTests
{
    [Fact]
    public void NegativeLicenseCostIsRejected()
    {
        var options = new DbContextOptionsBuilder<CinemaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using CinemaDbContext db = new CinemaDbContext(options);
        ITicketManager tickets = new TicketManager(db);
        BuyLicenseDto license = new BuyLicenseDto("Film", -10m);

        Assert.Null(tickets.BuyLicense(license));
        Assert.Empty(db.Movies);
    }

    [Fact]
    public void LicensePurchaseAddsMovieToTheNetwork()
    {
        var options = new DbContextOptionsBuilder<CinemaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using CinemaDbContext db = new CinemaDbContext(options);
        ITicketManager tickets = new TicketManager(db);
        db.Movies.Add(new Movie(3, "Pierwszy film", 100m));
        db.SaveChanges();

        MovieResult? result = tickets.BuyLicense(new BuyLicenseDto("Nowy film", 250m));
        db.ChangeTracker.Clear();

        Assert.Equal(new MovieResult(4, "Nowy film"), result);
        Movie saved = Assert.Single(db.Movies.Where(movie => movie.Id == 4));
        Assert.Equal(250m, saved.LicenseCost);
        Assert.Contains(result!, tickets.GetMovies());
    }
}
