namespace Model
{
    public class Rental
    {
        public const int LoanDays = 21;
        public int Id { get; set; }
        public int MovieId { get; set; }
        public int UserId { get; set; }
        public DateTime RentalDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public bool IsActive => ReturnedAt == null;
        public bool IsExpired => IsActive && DueDate.Date < DateTime.Today;

        public Movie Movie { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}
