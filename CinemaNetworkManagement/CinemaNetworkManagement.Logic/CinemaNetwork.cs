using CinemaNetworkManagement.Dal;
using CinemaNetworkManagement.DTO.DTOs;
using CinemaNetworkManagement.DTO.Results;
using CinemaNetworkManagement.Model;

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

    public List<CinemaResult> GetCinemas() => _db.Cinemas
        .OrderBy(cinema => cinema.Id)
        .Select(cinema => new CinemaResult(cinema.Id, cinema.Name, cinema.City, cinema.AddressLine, cinema.IsActive))
        .ToList();

    public List<RoomResult> GetRooms(int cinemaId) => _db.ScreeningRooms
        .Where(room => room.CinemaId == cinemaId && room.Cinema.IsActive)
        .OrderBy(room => room.Id)
        .Select(room => new RoomResult(room.Id, room.Name))
        .ToList();

    public int? AddCinema(AddCinemaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.City) ||
            string.IsNullOrWhiteSpace(dto.AddressLine))
            return null;

        int lastId = _db.Cinemas.Max(cinema => (int?)cinema.Id) ?? 0;
        if (lastId == int.MaxValue)
            return null;

        Cinema cinema = new Cinema(lastId + 1, dto.Name, dto.City, dto.AddressLine);
        _db.Cinemas.Add(cinema);
        return _db.SaveChanges() > 0 ? cinema.Id : null;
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
