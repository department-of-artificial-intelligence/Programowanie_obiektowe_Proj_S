namespace CinemaNetworkManagement.DTO.Results;

public record SeatPoolResult(string MovieTitle, string RoomName, int AvailableSeatCount,
    List<int> AvailableRows, decimal RegularPrice, decimal ReducedPrice);
