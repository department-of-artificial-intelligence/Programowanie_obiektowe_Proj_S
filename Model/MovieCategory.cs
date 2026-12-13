using Model.Enums;

namespace Model
{
    public class MovieCategory
    {
        public int MovieId { get; set; }
        public Category Category { get; set; }
        public Movie Movie { get; set; } = null!;
    }
}
