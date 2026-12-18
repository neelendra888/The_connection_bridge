using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace The_connection_bridge.Models
{
    public class Activity
    {
        [Key]
        public int Id { get; set; }

        // Kis student ki activity hai
        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; } = null!;

        // Activity ka type — "Login", "Logout", "LocationUpdate", "TaskCompleted"
        [Required]
        [StringLength(50)]
        public string ActivityType { get; set; } = string.Empty;

        // Extra detail — "Logged in from Delhi", "Completed Math homework"
        [StringLength(255)]
        public string? Description { get; set; }

        // Kab hua
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
