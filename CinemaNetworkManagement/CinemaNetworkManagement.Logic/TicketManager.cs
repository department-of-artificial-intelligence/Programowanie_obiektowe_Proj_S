using System.Linq.Expressions;
using CinemaNetworkManagement.Dal;
using CinemaNetworkManagement.DTO.DTOs;
using CinemaNetworkManagement.DTO.Results;
using CinemaNetworkManagement.Model;
using Microsoft.EntityFrameworkCore;

namespace CinemaNetworkManagement.Logic;

public class TicketManager : ITicketManager
{
    private readonly CinemaDbContext _db;

    public TicketManager(CinemaDbContext db)
    {
        _db = db;
    }

    public List<MovieResult> GetMovies() => _db.Movies.OrderBy(movie => movie.Id)
        .Select(movie => new MovieResult(movie.Id, movie.Title))
        .ToList();

    public MovieResult? BuyLicense(BuyLicenseDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || dto.LicenseCost < 0m)
            return null;

        int lastId = _db.Movies.Max(movie => (int?)movie.Id) ?? 0;
        if (lastId == int.MaxValue)
            return null;

        Movie movie = new Movie(lastId + 1, dto.Title, dto.LicenseCost);
        _db.Movies.Add(movie);
        _db.SaveChanges();
        return new MovieResult(movie.Id, movie.Title);
    }

    public SeatPoolResult? GetSeatPool(int cinemaId, int roomId, int movieId)
    {
        SeatPool? pool = LoadSeatPool(cinemaId, roomId, movieId);
        if (pool == null)
            return null;

        return new SeatPoolResult(pool.Movie.Title, pool.Room.Name, pool.GetAvailableSeatCount(),
            pool.GetAvailableRows(), RegularTicket.Fare, ReducedTicket.Fare);
    }

    public List<int> GetAvailableSeatsInRow(int cinemaId, int roomId, int movieId, int row)
    {
        SeatPool? pool = LoadSeatPool(cinemaId, roomId, movieId);
        return pool?.GetAvailableSeatsInRow(row) ?? [];
    }

    private SeatPool? LoadSeatPool(int cinemaId, int roomId, int movieId)
    {
        SeatPool? pool = _db.SeatPools
            .Include(item => item.Room).ThenInclude(room => room.Cinema)
            .Include(item => item.Movie)
            .Include(item => item.Tickets)
            .SingleOrDefault(item => item.IsOpen && item.RoomId == roomId && item.MovieId == movieId &&
                item.Room.CinemaId == cinemaId && item.Room.Cinema.IsActive);
        if (pool != null)
            return pool;

        ScreeningRoom? room = _db.ScreeningRooms
            .Include(item => item.Cinema)
            .SingleOrDefault(item => item.Id == roomId && item.CinemaId == cinemaId && item.Cinema.IsActive);
        if (room == null)
            return null;

        Movie? movie = _db.Movies.Find(movieId);
        return movie == null ? null : new SeatPool(0, movie, room);
    }

    public List<MovieSalesResult> GetMovieSales(int cinemaId)
    {
        Expression<Func<Ticket, bool>> salesFilter = ticket =>
            ticket.SeatPool.Room.CinemaId == cinemaId &&
            ticket.PurchasedAt != null && !ticket.IsCancelled;

        return _db.Tickets.AsNoTracking()
            .Where(salesFilter)
            .Include(ticket => ticket.SeatPool).ThenInclude(pool => pool.Movie)
            .ToList()
            .GroupBy(ticket => new { ticket.SeatPool.Movie.Id, ticket.SeatPool.Movie.Title })
            .OrderBy(group => group.Key.Title).ThenBy(group => group.Key.Id)
            .Select(group => new MovieSalesResult(group.Key.Id, group.Key.Title, group.Count(),
                group.Sum(ticket => ticket.Price)))
            .ToList();
    }

    public TicketResult? SellTicket(int cinemaId, int roomId, int movieId, int row, int seatNumber, bool isReduced = false)
    {
        SeatPool? pool = LoadSeatPool(cinemaId, roomId, movieId);
        if (pool == null)
            return null;

        bool newPool = pool.Id == 0;
        if (newPool)
        {
            int lastPoolId = _db.SeatPools.Max(item => (int?)item.Id) ?? 0;
            if (lastPoolId == int.MaxValue)
                return null;

            pool = new SeatPool(lastPoolId + 1, pool.Movie, pool.Room);
        }

        int lastTicketId = _db.Tickets.Max(ticket => (int?)ticket.Id) ?? 0;
        if (lastTicketId == int.MaxValue)
            return null;

        Ticket ticket = isReduced
            ? new ReducedTicket(lastTicketId + 1, pool, row, seatNumber)
            : new RegularTicket(lastTicketId + 1, pool, row, seatNumber);
        if (!pool.SellTicket(ticket))
            return null;

        if (newPool)
            _db.SeatPools.Add(pool);

        _db.SaveChanges();
        return new TicketResult(ticket.Id, ticket.Row, ticket.SeatNumber, ticket.Price);
    }
}

