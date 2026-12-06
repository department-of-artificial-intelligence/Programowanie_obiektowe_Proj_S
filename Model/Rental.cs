using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Rental
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public int UserId { get; set; }
        public DateTime RentalDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public bool IsActive { get; set; }
        public bool IsExpired { get; set; }

        public Movie Movie { get; set; } = null!;
        public User User { get; set; } = null!;

    }
}
