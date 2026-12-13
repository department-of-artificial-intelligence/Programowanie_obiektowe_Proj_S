namespace Services.DTO.Movies
{
    public class MovieActorDto
    {
        public int ActorId { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? CharacterName { get; set; }
    }
}
