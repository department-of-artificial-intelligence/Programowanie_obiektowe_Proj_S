using Model.Enums;

namespace Services.DTO.Posts
{
    public class ForumEntry
    {
        public EntryType Type { get; set; }
        public int Id { get; set; }
        public int? PostId { get; set; }
        public required string Movie { get; set; }
        public required string Author { get; set; }
        public required string Content { get; set; }
        public int? Grade { get; set; }
        public DateTime CreatedAt { get; set; }
        public ModerationStatus Status { get; set; }
        public int Likes { get; set; }
        public bool Liked { get; set; }
    }
}
