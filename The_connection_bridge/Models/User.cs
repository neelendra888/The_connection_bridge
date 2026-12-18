using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace The_connection_bridge.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = string.Empty;

        // Parent ke liye — unique 6 char code
        [StringLength(10)]
        public string? InviteCode { get; set; }

        // Student ke liye — linked parent
        public int? ParentId { get; set; }

        [ForeignKey("ParentId")]
        public User? Parent { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Activity> Activities { get; set; } = new List<Activity>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<Location> Locations { get; set; } = new List<Location>();
        public ICollection<User> LinkedStudents { get; set; } = new List<User>();
    }
}