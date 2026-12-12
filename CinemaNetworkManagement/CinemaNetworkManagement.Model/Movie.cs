namespace CinemaNetworkManagement.Model;

public class Movie
{
    public int Id { get; private set; }
    public string Title { get; set; }
    public decimal LicenseCost { get; private set; }

    public Movie(string title, decimal licenseCost)
    {
        Title = title;
        LicenseCost = licenseCost;
    }
}
