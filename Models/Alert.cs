using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WaterWastageManagement.Models
{
    public class Alert
    {
        [Key]
        public int AlertId { get; set; }

        [Required]
        [ForeignKey("SmartMeter")] // Tells EF this links to the SmartMeter object below
        public int MeterId { get; set; }

        // Navigation Property: This allows you to use .Include(a => a.SmartMeter) 
        // to get the serial number in your controller
        public virtual SmartMeters SmartMeter { get; set; }

        [Required]
        [StringLength(50)]
        public string AlertType { get; set; } // 'Leak Suspected', 'Abnormal Spike', etc.

        [StringLength(500)]
        public string Details { get; set; }

        public bool IsResolved { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}