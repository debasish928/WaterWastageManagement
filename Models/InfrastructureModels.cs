using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WaterWastageManagement.Models
{
    public class Zone
    {
        [Key] public int Id { get; set; }
        public string ZoneName { get; set; } = string.Empty;
        public double DailyInput { get; set; }
        public double DailyOutput { get; set; }
        public bool IsActive { get; set; } = true;

        // Needed for the Map
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        // Navigation property: One Zone has many Meters
        public virtual ICollection<SmartMeter>? SmartMeters { get; set; }
    }

    public class SmartMeter
    {
        [Key] public int MeterId { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        public double CurrentFlowRate { get; set; }
        public int PropertyId { get; set; }
        public DateTime InstalledAt { get; set; } = DateTime.Now;

        // Relationship: Links to a Zone
        public int ZoneId { get; set; }
        [ForeignKey("ZoneId")]
        public virtual Zone? Zone { get; set; }
    }

    //public class Alert
    //{
    //    [Key] public int AlertId { get; set; }
    //    public int MeterId { get; set; }

    //    [ForeignKey("MeterId")]
    //    public virtual SmartMeter? SmartMeter { get; set; }

    //    public string AlertType { get; set; } = string.Empty;
    //    public string Details { get; set; } = string.Empty;
    //    public bool IsResolved { get; set; } = false;
    //    public DateTime CreatedAt { get; set; } = DateTime.Now;
    //}

    public class WaterConsumptionLogs
    {
        [Key] public long LogId { get; set; }
        public int MeterId { get; set; }
        public DateTime Timestamp { get; set; }
        public decimal FlowRate { get; set; }
        public decimal TotalReading_M3 { get; set; }
    }
}