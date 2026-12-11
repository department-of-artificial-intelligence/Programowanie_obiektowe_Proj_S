namespace CinemaNetworkManagement.Model;

public class Movie
{
    public int Id { get; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public int DurationMinutes { get; set; }
    public int MinimumAge { get; set; }
    public decimal LicenseCost { get; }
    public DateTime LicenseValidFrom { get; }
    public DateTime LicenseValidTo { get; }

    public Movie(int id, string title, string genre, int durationMinutes, int minimumAge,
        decimal licenseCost, DateTime licenseValidFrom, DateTime licenseValidTo)
    {
        Id = id;
        Title = title;
        Genre = genre;
        DurationMinutes = durationMinutes;
        MinimumAge = minimumAge;
        LicenseCost = licenseCost;
        LicenseValidFrom = licenseValidFrom.Date;
        LicenseValidTo = licenseValidTo.Date;
    }

    public bool LicenseCovers(DateTime startTime, DateTime endTime) =>
        endTime > startTime && startTime.Date >= LicenseValidFrom && endTime.AddTicks(-1).Date <= LicenseValidTo;
}
