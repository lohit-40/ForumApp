using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ForumApp.Models
{
    public class Topic
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        public int UserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User User { get; set; }
        public ICollection<Reply> Replies { get; set; }
    }
}
