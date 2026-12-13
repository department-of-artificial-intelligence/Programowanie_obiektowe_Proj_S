namespace Services.DTO.Rentals
{
    public class QueueDto
    {
        public int MovieId { get; set; }
        public required string Title { get; set; }
        public int Position { get; set; }
        public bool Ready { get; set; }
    }
}
