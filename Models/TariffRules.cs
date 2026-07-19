using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WaterWastageManagement.Models
{
    public class TariffRules
    {
        [Key]
        public int TariffId { get; set; }

        [Required]
        [StringLength(50)]
        public string TierName { get; set; }

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        public decimal MinVolume_M3 { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal? MaxVolume_M3 { get; set; }

        [Required]
        [Column(TypeName = "decimal(6,2)")]
        public decimal RatePerCubicMeter { get; set; }

        public bool IsPeakHourRule { get; set; } = false;

        public DateTime EffectiveFrom { get; set; } = DateTime.Now;
    }
}