using CinemaNetworkManagement.Dal;
using CinemaNetworkManagement.Model;
using Microsoft.EntityFrameworkCore;

namespace CinemaNetworkManagement.Logic;

public enum CinemaDeactivationResult
{
    Removed,
    ActiveEmployments,
    CinemaUnavailable
}

public class CinemaNetwork
{
    private readonly CinemaDbContext _db;

    public CinemaNetwork(CinemaDbContext db)
    {
        _db = db;
    }

    public List<Cinema> GetCinemas() => _db.Cinemas
        .Include(cinema => cinema.Rooms)
        .OrderBy(cinema => cinema.Id).ToList();

    public bool AddCinema(Cinema cinema)
    {
        if (cinema.Id <= 0 || string.IsNullOrWhiteSpace(cinema.Name) || _db.Cinemas.Find(cinema.Id) != null)
            return false;

        _db.Cinemas.Add(cinema);
        return _db.SaveChanges() > 0;
    }

    public int? AddRoom(int cinemaId, string name, int rows, int seatsPerRow)
    {
        Cinema? cinema = _db.Cinemas.Find(cinemaId);
        if (cinema == null || !cinema.IsActive || string.IsNullOrWhiteSpace(name) ||
            rows <= 0 || seatsPerRow <= 0 || (long)rows * seatsPerRow > int.MaxValue)
            return null;

        int lastId = _db.ScreeningRooms.Max(room => (int?)room.Id) ?? 0;
        if (lastId == int.MaxValue)
            return null;

        ScreeningRoom room = new ScreeningRoom(lastId + 1, name, cinema, rows, seatsPerRow);
        return cinema.AddRoom(room) && _db.SaveChanges() > 0 ? room.Id : null;
    }

    public CinemaDeactivationResult DeactivateCinema(int cinemaId)
    {
        Cinema? cinema = _db.Cinemas.Find(cinemaId);
        if (cinema == null || !cinema.IsActive)
            return CinemaDeactivationResult.CinemaUnavailable;
        if (_db.Employments.Any(employment => employment.CinemaId == cinemaId && employment.EndDate == null))
            return CinemaDeactivationResult.ActiveEmployments;
        if (!cinema.Deactivate())
            return CinemaDeactivationResult.CinemaUnavailable;

        _db.SaveChanges();
        return CinemaDeactivationResult.Removed;
    }
}
