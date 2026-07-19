using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WaterWastageManagement.Models
{
    public class WaterConsumptionLog
    {
        [Key]
        public long LogId { get; set; }

        [Required]
        public int MeterId { get; set; }

        // Navigation property to link back to the SmartMeter
        [ForeignKey("MeterId")]
        public virtual SmartMeters? SmartMeter { get; set; }

        [Required]
        public DateTime Timestamp { get; set; }

        [Required]
        [Column(TypeName = "decimal(6,2)")]
        [Range(0, 9999.99)]
        public decimal FlowRateLitersPerMin { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,3)")]
        public decimal TotalReading_M3 { get; set; }
    }
}