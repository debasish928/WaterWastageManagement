using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WaterWastageManagement.Models
{
    public class SmartMeters
    {
        [Key]
        public int MeterId { get; set; }
        [Required]
        [Column(TypeName = "decimal(6,2)")]
        public decimal CurrentFlowRate { get; set; } = 0.0m;
        [Display(Name = "Is Main Meter")]
        public bool IsMainMeter { get; set; } = false;

        [Display(Name = "Property")]
        public int? PropertyId { get; set; }

        [ForeignKey("PropertyId")]
        public virtual Property? Property { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "Serial Number")]
        public string SerialNumber { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Active"; // 'Active', 'Suspended', 'Maintenance'

        [Required, DataType(DataType.Date)]
        [Display(Name = "Installation Date")]
        public DateTime InstalledAt { get; set; } = DateTime.Now;

        [Display(Name = "Firmware Version")]
        public string? LastFirmwareVersion { get; set; }
    }
}