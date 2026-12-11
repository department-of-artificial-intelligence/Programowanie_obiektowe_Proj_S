namespace CinemaNetworkManagement.Model;

public class ScreeningRoom
{
    private readonly List<Screening> _screenings = new List<Screening>();

    public int Id { get; }
    public string Name { get; set; }
    public Cinema Cinema { get; }
    public int RowCount { get; }
    public int SeatsPerRow { get; }
    public int Capacity => RowCount * SeatsPerRow;
    public List<Screening> Screenings => new List<Screening>(_screenings);

    public ScreeningRoom(int id, string name, Cinema cinema, int rows, int seatsPerRow)
    {
        if (rows <= 0)
            throw new ArgumentOutOfRangeException(nameof(rows));
        if (seatsPerRow <= 0 || (long)rows * seatsPerRow > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(seatsPerRow));

        Id = id;
        Name = name;
        Cinema = cinema;
        RowCount = rows;
        SeatsPerRow = seatsPerRow;
    }

    public bool ContainsSeat(int row, int seatNumber) =>
        row >= 1 && row <= RowCount && seatNumber >= 1 && seatNumber <= SeatsPerRow;

    public bool AddScreening(Screening screening)
    {
        if (screening.Room != this || !Cinema.IsActive || _screenings.Exists(s => s.Id == screening.Id))
            return false;

        // Seans moze zaczynac sie dokladnie wtedy, gdy poprzedni sie konczy.
        bool overlaps = _screenings.Exists(s => !s.IsCancelled &&
            screening.StartTime < s.EndTime && s.StartTime < screening.EndTime);
        if (overlaps)
            return false;

        _screenings.Add(screening);
        return true;
    }
}
