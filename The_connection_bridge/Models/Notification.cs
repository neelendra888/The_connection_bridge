using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace The_connection_bridge.Models
{
    public class Notification
    {
        [Key]
        public int Id { get; set; }

        // Kisko notification bheja — Parent ya Student
        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; } = null!;

        // Notification ka message — "Your child reached home"
        [Required]
        [StringLength(500)]
        public string Message { get; set; } = string.Empty;

        // Type — "LocationAlert", "ActivityAlert", "SystemMessage"
        [StringLength(50)]
        public string NotificationType { get; set; } = "SystemMessage";

        // Padha ya nahi
        public bool IsRead { get; set; } = false;

        // Kab bheja
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Kab padha (null = abhi tak nahi padha)
        public DateTime? ReadAt { get; set; }
    }
}
