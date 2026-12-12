namespace CinemaNetworkManagement.Model;

public class Movie
{
    public int Id { get; private set; }
    public string Title { get; set; }
    public decimal LicenseCost { get; private set; }

    public Movie(int id, string title, decimal licenseCost)
    {
        Id = id;
        Title = title;
        LicenseCost = licenseCost;
    }
}
