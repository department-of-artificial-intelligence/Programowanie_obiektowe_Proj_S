namespace CinemaNetworkManagement.Model;

public class Cinema
{
    private readonly List<ScreeningRoom> _rooms = new List<ScreeningRoom>();
    private readonly List<Customer> _customers = new List<Customer>();

    public int Id { get; private set; }
    public string Name { get; set; }
    public string City { get; private set; }
    public string AddressLine { get; private set; }
    public bool IsActive { get; private set; }
    public List<ScreeningRoom> Rooms => new List<ScreeningRoom>(_rooms);
    public List<Customer> Customers => new List<Customer>(_customers);

    public Cinema(int id, string name, string city, string addressLine)
    {
        Id = id;
        Name = name;
        City = city;
        AddressLine = addressLine;
        IsActive = true;
    }

    public bool RegisterCustomer(Customer customer)
    {
        if (!IsActive || customer.Id <= 0 || _customers.Exists(item => item.Id == customer.Id))
            return false;

        _customers.Add(customer);
        return true;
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
        DateTime now = DateTime.Now;
        if (!IsActive || _rooms.SelectMany(room => room.Screenings)
            .Any(screening => !screening.IsCancelled && screening.StartTime >= now))
            return false;

        IsActive = false;
        return true;
    }
}
