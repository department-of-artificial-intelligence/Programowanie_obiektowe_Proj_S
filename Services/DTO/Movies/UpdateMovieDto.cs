namespace Services.DTO.Movies
{
    public class UpdateMovieDto : CreateMovieDto
    {
        public required int Id { get; set; }
    }
}
