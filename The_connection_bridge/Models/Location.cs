using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace The_connection_bridge.Models
{
    public class Location
    {
       
            [Key]
            public int Id { get; set; }

            // Kis student ki location hai
            [Required]
            public int UserId { get; set; }

            [ForeignKey("UserId")]
            public User User { get; set; } = null!;

            // GPS coordinates — double kyunki decimal precision chahiye
            // Example: 21.2514° N, 81.6296° E (Raipur)
            [Required]
            public double Latitude { get; set; }

            [Required]
            public double Longitude { get; set; }

            // Optional — "School", "Home", "Market"
            [StringLength(200)]
            public string? Address { get; set; }
            public DateTime Timestamp { get; set; }


        // Kab location update hui
        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
        }
}
