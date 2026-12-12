using CinemaNetworkManagement.DTO;
using CinemaNetworkManagement.Model;

namespace CinemaNetworkManagement.Logic;

public interface ITicketManager
{
    List<MovieResultDto> GetMovies();
    MovieResultDto? BuyLicense(BuyLicenseDto dto);
    SeatPool? GetSeatPool(int cinemaId, int roomId, int movieId);
    List<MovieSalesDto> GetMovieSales(int cinemaId);
    Ticket? SellTicket(int cinemaId, int roomId, int movieId, int row, int seatNumber, bool isReduced = false);
}
