using Microsoft.EntityFrameworkCore;

namespace Project.Data
{
    public class SmartHomeContext : DbContext
    {
        public DbSet<AverageRecord> AverageRecords => Set<AverageRecord>();
        public DbSet<FixedDeviceConfigRecord> FixedDeviceConfigs => Set<FixedDeviceConfigRecord>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=smarthome_ef.db");
            }
        }
    }
}