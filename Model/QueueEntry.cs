namespace Model
{
    public class QueueEntry
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public int UserId { get; set; }
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
        public Movie Movie { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}
