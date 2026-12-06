using Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Comment
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        public int AuthorId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public ModerationStatus ModerationStatus { get; set; } = ModerationStatus.Pending;

        public Post Post { get; set; } = null!;
        public User Author { get; set; } = null!;
    }
}
