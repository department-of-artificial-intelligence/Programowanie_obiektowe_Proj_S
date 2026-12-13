namespace Model
{
    public class Movie
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Producer { get; set; }
        public required string Director { get; set; }
        public int YearOfRelease { get; set; }
        public ICollection<MovieCategory> Categories { get; set; } = new List<MovieCategory>();
        public ICollection<MovieActor> Actors { get; set; } = new List<MovieActor>();
        public int AwardCount { get; set; }
        public string TrailerUrl { get; set; } = string.Empty;
        public bool IsActiveInCatalog { get; set; } = true;
    }
}
