using CinemaNetwork.Domain;
using CinemaNetwork.Persistence;
using CinemaNetwork.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddDbContext<CinemaDbContext>(options =>
    options.UseSqlite("Data Source=cinema.db"));

services.AddSingleton<ITicketPricingStrategy, StandardCinemaPricingStrategy>();
services.AddScoped<IScreeningQueryService, ScreeningQueryService>();
services.AddScoped<ITicketBookingService, TicketBookingService>();
services.AddScoped<ICatalogAdministrationService, CatalogAdministrationService>();

await using var provider = services.BuildServiceProvider();

using var scope = provider.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<CinemaDbContext>();
await dbContext.Database.EnsureCreatedAsync();

if (!await dbContext.Cinemas.AnyAsync())
{
    dbContext.Cinemas.Add(new Cinema
    {
        Name = "Cinema Centrum",
        City = "Poznań",
        Address = "ul. Przykładowa 10",
        Halls =
        [
            new Hall
            {
                Name = "Sala 1",
                Seats =
                [
                    new Seat { Row = 1, SeatNumber = 1, Type = SeatType.Standard },
                    new Seat { Row = 1, SeatNumber = 2, Type = SeatType.Vip },
                    new Seat { Row = 1, SeatNumber = 3, Type = SeatType.Disabled }
                ]
            }
        ]
    });
    await dbContext.SaveChangesAsync();
}

var adminService = scope.ServiceProvider.GetRequiredService<ICatalogAdministrationService>();
var queryService = scope.ServiceProvider.GetRequiredService<IScreeningQueryService>();
var bookingService = scope.ServiceProvider.GetRequiredService<ITicketBookingService>();

var firstSeatId = await dbContext.Seats.Select(s => s.Id).FirstAsync();
var firstHallId = await dbContext.Halls.Select(h => h.Id).FirstAsync();

var movieId = await adminService.AddMovieAsync(new Movie
{
    Title = "Incepcja",
    Description = "Thriller science fiction",
    DurationMinutes = 148,
    AgeRating = 13,
    CriticsRating = 8.7
});

var scheduled = await adminService.TryScheduleScreeningAsync(new Screening
{
    MovieId = movieId,
    HallId = firstHallId,
    StartTime = DateTime.UtcNow.AddHours(3),
    Format = ScreeningFormat.Imax,
    BasePrice = 30.00m
});

Console.WriteLine($"Seans dodany: {scheduled}");

var screenings = await queryService.SearchAsync(
    new ScreeningFilter(null, DateTime.UtcNow, null, null));

if (screenings.Count > 0)
{
    var outcome = await bookingService.BookTicketAsync(new BookTicketRequest(
        screenings[0].Id,
        firstSeatId,
        "klient@example.com"));

    Console.WriteLine($"Rezerwacja: {outcome.Success} | {outcome.Message} | TicketId: {outcome.TicketId}");
}