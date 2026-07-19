namespace WaterWastageManagement.Models
{
    public class AdminDashboardViewModel
    {
        public double TotalSupplied { get; set; }
        public double TotalConsumed { get; set; }
        public int ActiveLeaks { get; set; }
        public List<Zone> Zones { get; set; } = new();
        public List<ZoneMapItem> ZoneMapItems { get; set; } = new();
        public List<SmartMeter> RecentMeters { get; set; } = new();
    }

    public class ZoneMapItem
    {
        public string ZoneName { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool IsActive { get; set; }
        public int UserCount { get; set; }
    }
}
