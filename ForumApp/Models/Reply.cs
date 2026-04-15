using System;
using System.ComponentModel.DataAnnotations;

namespace ForumApp.Models
{
    public class Reply
    {
        public int Id { get; set; }

        public int TopicId { get; set; }

        public int UserId { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Topic Topic { get; set; }
        public User User { get; set; }
    }
}
