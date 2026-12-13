using Model.Enums;

namespace Services.DTO.Movies
{
    public class MovieDto
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string Producer { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public int YearOfRelease { get; set; }
        public List<Category> Categories { get; set; } = new();
        public List<MovieActorDto> Actors { get; set; } = new();
        public int AwardCount { get; set; }
        public string? TrailerUrl { get; set; }
        public bool IsActiveInCatalog { get; set; }
        public bool IsAvailable { get; set; }
        public double? ReviewerGrade { get; set; }
        public int RentalCount { get; set; }
    }
}
