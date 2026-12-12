using CinemaNetworkManagement.Dal;
using CinemaNetworkManagement.DTO.Results;
using CinemaNetworkManagement.Logic;
using CinemaNetworkManagement.Model;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CinemaNetworkManagement.Tests;

public class SeatPoolTests
{
    [Fact]
    public void RegularAndReducedTicketsKeepTheirPricesAndShareSeats()
    {
        using CinemaDbContext db = CreateDatabase();
        ITicketManager manager = new TicketManager(db);

        Assert.Equal(new TicketResult(1, 1, 1, 25m), manager.SellTicket(1, 1, 1, 1, 1, isReduced: true));
        Assert.Null(manager.SellTicket(1, 1, 1, 1, 1));
        Assert.NotNull(manager.SellTicket(1, 1, 1, 1, 2));
        db.ChangeTracker.Clear();

        List<Ticket> tickets = db.Tickets.OrderBy(ticket => ticket.Id).ToList();
        Assert.Equal(2, tickets.Count);
        Assert.IsType<ReducedTicket>(tickets[0]);
        Assert.IsType<RegularTicket>(tickets[1]);
        Assert.Equal(25m, tickets[0].Price);
        Assert.Equal(40m, tickets[1].Price);
        Assert.Null(manager.SellTicket(1, 1, 1, 1, 2, isReduced: true));
        Assert.Equal(new MovieSalesResult(1, "Film", 2, 65m), Assert.Single(manager.GetMovieSales(1)));
    }

    [Fact]
    public void SeatAvailabilityIsSeparateForEachFilmAndRoom()
    {
        using CinemaDbContext db = CreateDatabase();
        TicketManager manager = new TicketManager(db);

        SeatPoolResult? preview = manager.GetSeatPool(1, 1, 1);
        Assert.NotNull(preview);
        Assert.Equal(4, preview.AvailableSeatCount);
        Assert.Equal("Film", preview.MovieTitle);
        Assert.Equal("Sala 1", preview.RoomName);
        Assert.Equal(40m, preview.RegularPrice);
        Assert.Equal(25m, preview.ReducedPrice);
        Assert.Empty(db.SeatPools);
        Assert.Null(manager.SellTicket(2, 1, 1, 1, 1));
        Assert.Null(manager.SellTicket(1, 1, 1, 1, 3));
        Assert.Empty(db.SeatPools);
        TicketResult? ticket = manager.SellTicket(1, 1, 1, 1, 1);
        Assert.NotNull(ticket);
        Assert.Equal(40m, ticket.Price);
        db.ChangeTracker.Clear();

        Assert.Null(manager.SellTicket(1, 1, 1, 1, 1));
        Assert.NotNull(manager.SellTicket(1, 1, 2, 1, 1));
        Assert.NotNull(manager.SellTicket(1, 2, 1, 1, 1));
        Assert.Equal(3, db.SeatPools.Count());
    }

    [Fact]
    public void FullRowIsHiddenAndCancellationMakesSeatVisibleAgain()
    {
        using CinemaDbContext db = CreateDatabase();
        TicketManager manager = new TicketManager(db);
        Assert.NotNull(manager.SellTicket(1, 1, 1, 1, 1));
        Assert.NotNull(manager.SellTicket(1, 1, 1, 1, 2));
        Assert.NotNull(manager.SellTicket(1, 1, 1, 2, 1));
        SeatPoolResult? pool = manager.GetSeatPool(1, 1, 1);
        Assert.NotNull(pool);

        Assert.Equal(new[] { 2 }, pool.AvailableRows);
        Assert.Equal(new[] { 2 }, manager.GetAvailableSeatsInRow(1, 1, 1, 2));
        Assert.Empty(manager.GetAvailableSeatsInRow(1, 1, 1, 3));
        Assert.True(db.SeatPools.Include(item => item.Tickets).Single().CancelTicket(1));
        db.SaveChanges();
        db.ChangeTracker.Clear();
        Assert.Equal(new[] { 1, 2 }, manager.GetSeatPool(1, 1, 1)!.AvailableRows);
        Assert.Equal(new[] { 1 }, manager.GetAvailableSeatsInRow(1, 1, 1, 1));
    }

    [Fact]
    public void MovieSalesCombineRoomsAndExcludeCancelledTicketsAndOtherCinemas()
    {
        using CinemaDbContext db = CreateDatabase();
        TicketManager manager = new TicketManager(db);
        Assert.NotNull(manager.SellTicket(1, 1, 1, 1, 1));
        TicketResult? cancelled = manager.SellTicket(1, 1, 1, 1, 2);
        Assert.NotNull(cancelled);
        Assert.True(db.SeatPools.Include(item => item.Tickets).Single().CancelTicket(cancelled.Id));
        db.SaveChanges();
        Assert.NotNull(manager.SellTicket(1, 2, 1, 1, 1));
        Assert.NotNull(manager.SellTicket(2, 3, 1, 1, 1));
        db.ChangeTracker.Clear();

        MovieSalesResult sale = Assert.Single(manager.GetMovieSales(1));
        Assert.Equal(new MovieSalesResult(1, "Film", 2, 80m), sale);
    }

    [Fact]
    public void CinemaRemovalPreservesSoldTicketsAndStopsSales()
    {
        using CinemaDbContext db = CreateDatabase();
        TicketManager manager = new TicketManager(db);
        CinemaNetwork network = new CinemaNetwork(db);
        Assert.NotNull(manager.SellTicket(1, 1, 1, 1, 1));

        Assert.Equal(CinemaDeactivationResult.Removed, network.DeactivateCinema(1));
        db.ChangeTracker.Clear();

        Assert.Null(manager.SellTicket(1, 1, 1, 1, 2));
        Ticket ticket = Assert.Single(db.Tickets);
        Assert.False(ticket.IsCancelled);
        Assert.Equal(40m, ticket.Price);
    }

    private static CinemaDbContext CreateDatabase()
    {
        var options = new DbContextOptionsBuilder<CinemaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        CinemaDbContext db = new CinemaDbContext(options);
        Cinema first = new Cinema(1, "Centrum", "Czestochowa", "Kinowa 1");
        Cinema second = new Cinema(2, "Polnoc", "Czestochowa", "Kinowa 2");
        first.AddRoom(new ScreeningRoom(1, "Sala 1", first, 2, 2));
        first.AddRoom(new ScreeningRoom(2, "Sala 2", first, 2, 2));
        second.AddRoom(new ScreeningRoom(3, "Sala 1", second, 2, 2));
        db.Cinemas.AddRange(first, second);
        db.Movies.AddRange(new Movie(1, "Film", 250m), new Movie(2, "Drugi film", 250m));
        db.SaveChanges();
        return db;
    }
}
