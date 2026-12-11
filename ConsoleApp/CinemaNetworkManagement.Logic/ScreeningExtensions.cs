using CinemaNetworkManagement.Model;

namespace CinemaNetworkManagement.Logic;

public static class ScreeningExtensions
{
    public static List<int> GetAvailableRows(this Screening screening) =>
        Enumerable.Range(1, screening.Room.RowCount)
            .Where(row => Enumerable.Range(1, screening.Room.SeatsPerRow)
                .Any(number => screening.IsSeatAvailable(row, number)))
            .ToList();

    public static List<int> GetAvailableSeatsInRow(this Screening screening, int row) =>
        Enumerable.Range(1, screening.Room.SeatsPerRow)
            .Where(number => screening.IsSeatAvailable(row, number))
            .ToList();
}
