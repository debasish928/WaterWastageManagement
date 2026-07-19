using Microsoft.EntityFrameworkCore;

namespace WaterWastageManagement.Models
{
    public class ProjectContext : DbContext
    {
        public ProjectContext(DbContextOptions<ProjectContext> options) : base(options) { }

        // Only add Database Entities (Tables) here
        public DbSet<User> TblUser { get; set; }
 
        public DbSet<Admin> TblAdmin { get; set; }
        public DbSet<Zone> Zones { get; set; }
        public DbSet<SmartMeter> SmartMeters { get; set; }
        public DbSet<SmartMeters> TblSmartMeters { get; set; }
        //public DbSet<Alert> Alerts { get; set; }
        public DbSet<Property> Property { get; set; }
        public DbSet<WaterConsumptionLog> WaterConsumptionLog { get; set; }
        public DbSet<WaterConsumptionLogs> WaterConsumptionLogs { get; set; }
        public DbSet<Alert> Alert { get; set; }
        public DbSet<TariffRules> TariffRules { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Admin>().HasData(
                new Admin { Email = "Admin@Gmail.Com", Password = "Admin" }
            );
        }
    }
}