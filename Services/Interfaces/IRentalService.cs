using Services.DTO.Rentals;

namespace Services.Interfaces
{
    public interface IRentalService
    {
        Task<List<RentalDto>> HistoryAsync();
        Task<List<QueueDto>> QueueAsync();
        Task<DateTime> RentAsync(int movieId);
        Task ReturnAsync(int rentalId);
        Task<int> JoinQueueAsync(int movieId);
        Task LeaveQueueAsync(int movieId);
    }
}
