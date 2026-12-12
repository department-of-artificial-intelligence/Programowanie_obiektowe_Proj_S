using CinemaNetworkManagement.DTO.DTOs;
using CinemaNetworkManagement.DTO.Results;

namespace CinemaNetworkManagement.Logic;

public interface ITicketManager
{
    List<MovieResult> GetMovies();
    MovieResult? BuyLicense(BuyLicenseDto dto);
    SeatPoolResult? GetSeatPool(int cinemaId, int roomId, int movieId);
    List<int> GetAvailableSeatsInRow(int cinemaId, int roomId, int movieId, int row);
    List<MovieSalesResult> GetMovieSales(int cinemaId);
    TicketResult? SellTicket(int cinemaId, int roomId, int movieId, int row, int seatNumber, bool isReduced = false);
}
