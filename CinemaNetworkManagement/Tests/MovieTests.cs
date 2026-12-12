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
    public void LicenseCostCanBeZeroButMustFitTheDatabaseColumn()
    {
        var options = new DbContextOptionsBuilder<CinemaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using CinemaDbContext db = new CinemaDbContext(options);
        ITicketManager tickets = new TicketManager(db);

        Assert.Null(tickets.BuyLicense(new BuyLicenseDto("Film", 10_000_000_000_000_000m)));
        Assert.Empty(db.Movies);
        Assert.NotNull(tickets.BuyLicense(new BuyLicenseDto("Film", 9_999_999_999_999_999.99m)));
        Assert.NotNull(tickets.BuyLicense(new BuyLicenseDto("Drugi film", 0m)));
    }

    [Fact]
    public void LicensePurchaseAddsMovieToTheNetwork()
    {
        var options = new DbContextOptionsBuilder<CinemaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using CinemaDbContext db = new CinemaDbContext(options);
        ITicketManager tickets = new TicketManager(db);
        Movie first = new Movie("Pierwszy film", 100m);
        db.Movies.Add(first);
        db.SaveChanges();

        MovieResult? result = tickets.BuyLicense(new BuyLicenseDto("Nowy film", 250m));
        db.ChangeTracker.Clear();

        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        Assert.NotEqual(first.Id, result.Id);
        Movie saved = db.Movies.Single(movie => movie.Id == result.Id);
        Assert.Equal("Nowy film", saved.Title);
        Assert.Equal(250m, saved.LicenseCost);
        Assert.Contains(result, tickets.GetMovies());
    }
}
