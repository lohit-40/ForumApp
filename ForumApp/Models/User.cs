using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ForumApp.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "User"; // Can be 'User' or 'Admin'

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Topic> Topics { get; set; }
        public ICollection<Reply> Replies { get; set; }
    }
}
