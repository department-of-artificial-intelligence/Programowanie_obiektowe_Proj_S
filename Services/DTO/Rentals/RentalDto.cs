namespace Services.DTO.Rentals
{
    public class RentalDto
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public required string Title { get; set; }
        public DateTime Start { get; set; }
        public DateTime Due { get; set; }
        public DateTime? Returned { get; set; }
        public bool Overdue => Returned == null && Due.Date < DateTime.Today;
    }
}
