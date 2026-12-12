using CinemaNetworkManagement.Model;

namespace CinemaNetworkManagement.Logic;

public static class SeatPoolExtensions
{
    public static List<int> GetAvailableRows(this SeatPool pool) =>
        Enumerable.Range(1, pool.Room.RowCount)
            .Where(row => Enumerable.Range(1, pool.Room.SeatsPerRow)
                .Any(number => pool.IsSeatAvailable(row, number)))
            .ToList();

    public static List<int> GetAvailableSeatsInRow(this SeatPool pool, int row) =>
        Enumerable.Range(1, pool.Room.SeatsPerRow)
            .Where(number => pool.IsSeatAvailable(row, number))
            .ToList();
}
