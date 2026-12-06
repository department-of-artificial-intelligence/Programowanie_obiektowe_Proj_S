using System;
using System.Collections.Generic;
using System.Text;
using Model.Enums;
namespace Model
{
    public class Post
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public int AuthorId { get; set; }
        public string Content { get; set; } = string.Empty;
        public int? Grade { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ModerationStatus ModerationStatus { get; set; } = ModerationStatus.Pending;

        public User Author { get; set; } = null!;
        public Movie Movie { get; set; } = null!;
    }
}
