namespace Model
{
    public class Actor
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public DateOnly? BirthDate { get; set; }
        public string? Nationality { get; set; }
        public ICollection<MovieActor> Movies { get; set; } = new List<MovieActor>();
    }
}
