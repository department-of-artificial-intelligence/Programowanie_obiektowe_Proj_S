namespace CinemaNetworkManagement.Model;

public class Cinema
{
    private readonly List<ScreeningRoom> _rooms = new List<ScreeningRoom>();

    public int Id { get; private set; }
    public string Name { get; set; }
    public string City { get; private set; }
    public string AddressLine { get; private set; }
    public bool IsActive { get; private set; }
    public List<ScreeningRoom> Rooms => new List<ScreeningRoom>(_rooms);

    public Cinema(int id, string name, string city, string addressLine)
    {
        Id = id;
        Name = name;
        City = city;
        AddressLine = addressLine;
        IsActive = true;
    }

    public bool AddRoom(ScreeningRoom room)
    {
        if (!IsActive || room.Cinema != this || _rooms.Exists(existing => existing.Id == room.Id))
            return false;

        _rooms.Add(room);
        return true;
    }

    public bool Deactivate()
    {
        if (!IsActive)
            return false;

        IsActive = false;
        return true;
    }
}
