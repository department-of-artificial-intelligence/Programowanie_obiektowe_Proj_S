using Model.Enums;

namespace Services.DTO.Movies
{
    public class CreateMovieDto
    {
        public required string Title { get; set; }
        public required string Producer { get; set; }
        public required string Director { get; set; }
        public int YearOfRelease { get; set; }
        public int AwardCount { get; set; }
        public string TrailerUrl { get; set; } = "";
        public List<Category> Categories { get; set; } = new();
        public List<MovieActorDto> Actors { get; set; } = new();
    }
}
