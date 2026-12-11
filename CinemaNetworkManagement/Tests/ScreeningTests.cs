using CinemaNetworkManagement.Logic;
using CinemaNetworkManagement.Model;
using Xunit;

namespace CinemaNetworkManagement.Tests;

public class ScreeningTests
{
    [Fact]
    public void SameSeatCanBeSoldOncePerScreening()
    {
        var (screening, customer) = CreateScreening();
        Screening next = new Screening(2, screening.Movie, screening.Room, screening.EndTime, 40m);

        Assert.True(screening.SellTicket(new Ticket(1, customer, screening, 1, 1)));
        Assert.False(screening.SellTicket(new Ticket(2, customer, screening, 1, 1)));
        Assert.True(next.SellTicket(new Ticket(3, customer, next, 1, 1)));
    }

    [Fact]
    public void FullRowIsHiddenAndCancellationMakesSeatVisibleAgain()
    {
        var (screening, customer) = CreateScreening();
        Assert.True(screening.SellTicket(new Ticket(1, customer, screening, 1, 1)));
        Assert.True(screening.SellTicket(new Ticket(2, customer, screening, 1, 2)));
        Assert.True(screening.SellTicket(new Ticket(3, customer, screening, 2, 1)));

        Assert.Equal(new[] { 2 }, screening.GetAvailableRows());
        Assert.Equal(new[] { 2 }, screening.GetAvailableSeatsInRow(2));
        Assert.Empty(screening.GetAvailableSeatsInRow(3));

        Assert.True(screening.CancelTicket(1));
        Assert.Equal(new[] { 1, 2 }, screening.GetAvailableRows());
        Assert.Equal(new[] { 1 }, screening.GetAvailableSeatsInRow(1));
    }

    [Fact]
    public void SoldTicketUsesItsDiscountPercentage()
    {
        var (screening, customer) = CreateScreening();
        Ticket ticket = new Ticket(1, customer, screening, 1, 1, 25m);

        Assert.True(screening.SellTicket(ticket));
        Assert.Equal(30m, ticket.Price);
    }

    private static (Screening Screening, Customer Customer) CreateScreening()
    {
        DateTime day = new DateTime(2026, 12, 1);
        Cinema cinema = new Cinema(1, "Centrum", "Czestochowa", "Kinowa 1");
        Customer customer = new Customer(1, "Anna", "Nowak", "anna@example.com", 0);
        cinema.RegisterCustomer(customer);
        ScreeningRoom room = new ScreeningRoom(1, "Sala 1", cinema, 2, 2);
        Movie movie = new Movie(1, "Film", "Dramat", 120, 0, 250m, day, day);
        return (new Screening(1, movie, room, day.AddHours(18), 40m), customer);
    }
}
