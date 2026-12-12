namespace CinemaNetworkManagement.Model;

public class ScreeningRoom
{
    public int Id { get; private set; }
    public string Name { get; set; } = null!;
    public int CinemaId { get; private set; }
    public Cinema Cinema { get; private set; } = null!;
    public int RowCount { get; private set; }
    public int SeatsPerRow { get; private set; }
    public int Capacity => RowCount * SeatsPerRow;

    private ScreeningRoom() { }

    public ScreeningRoom(int id, string name, Cinema cinema, int rows, int seatsPerRow)
    {
        if (rows <= 0)
            throw new ArgumentOutOfRangeException(nameof(rows));
        if (seatsPerRow <= 0 || (long)rows * seatsPerRow > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(seatsPerRow));

        Id = id;
        Name = name;
        CinemaId = cinema.Id;
        Cinema = cinema;
        RowCount = rows;
        SeatsPerRow = seatsPerRow;
    }

    public bool ContainsSeat(int row, int seatNumber) =>
        row >= 1 && row <= RowCount && seatNumber >= 1 && seatNumber <= SeatsPerRow;
}
