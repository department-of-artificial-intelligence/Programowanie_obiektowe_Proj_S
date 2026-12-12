using CinemaNetworkManagement.DTO.DTOs;
using CinemaNetworkManagement.DTO.Results;

namespace CinemaNetworkManagement.Logic;

public interface ICinemaNetwork
{
    List<CinemaResult> GetCinemas();
    List<RoomResult> GetRooms(int cinemaId);
    int? AddCinema(AddCinemaDto dto);
    int? AddRoom(int cinemaId, string name, int rows, int seatsPerRow);
    CinemaDeactivationResult DeactivateCinema(int cinemaId);
}
