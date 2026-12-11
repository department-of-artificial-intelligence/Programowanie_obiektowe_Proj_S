using CinemaNetworkManagement.Model;

namespace CinemaNetworkManagement.Logic;

public class CinemaNetwork
{
    private readonly ICinemasSource _cinemas;
    public string Name { get; set; }

    public CinemaNetwork(string name, ICinemasSource cinemas)
    {
        Name = name;
        _cinemas = cinemas;
    }

    public List<Cinema> GetCinemas() => _cinemas.AllCinemas();

    public bool AddCinema(Cinema cinema) =>
        cinema.Id > 0 && !string.IsNullOrWhiteSpace(cinema.Name) && _cinemas.AddCinema(cinema);

    public bool AddRoom(int cinemaId, int roomId, string name, int rows, int seatsPerRow)
    {
        List<Cinema> cinemas = GetCinemas();
        Cinema? cinema = cinemas.Find(item => item.Id == cinemaId && item.IsActive);
        if (cinema == null || roomId <= 0 || string.IsNullOrWhiteSpace(name) ||
            rows <= 0 || seatsPerRow <= 0 || (long)rows * seatsPerRow > int.MaxValue ||
            cinemas.Any(item => item.Rooms.Exists(room => room.Id == roomId)))
            return false;

        ScreeningRoom room = new ScreeningRoom(roomId, name, cinema, rows, seatsPerRow);
        return cinema.AddRoom(room) && _cinemas.UpdateCinema(cinema);
    }

    public bool RegisterCustomer(int cinemaId, Customer customer)
    {
        List<Cinema> cinemas = GetCinemas();
        Cinema? cinema = cinemas.Find(item => item.Id == cinemaId);
        if (cinema == null || string.IsNullOrWhiteSpace(customer.FirstName) ||
            string.IsNullOrWhiteSpace(customer.LastName) ||
            cinemas.Any(item => item.Customers.Exists(person => person.Id == customer.Id)))
            return false;

        return cinema.RegisterCustomer(customer) && _cinemas.UpdateCinema(cinema);
    }

    public bool DeactivateCinema(int cinemaId)
    {
        Cinema? cinema = GetCinemas().Find(item => item.Id == cinemaId);
        return cinema != null && cinema.Deactivate() && _cinemas.UpdateCinema(cinema);
    }
}
