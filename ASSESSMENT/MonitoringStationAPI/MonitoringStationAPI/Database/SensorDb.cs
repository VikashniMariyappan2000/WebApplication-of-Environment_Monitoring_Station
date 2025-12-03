using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using MonitoringStationAPI.Model;

namespace MonitoringStationAPI.Database;

public class SensorDb : DbContext{
        public SensorDb(DbContextOptions<SensorDb> options) : base(options) { }
        public DbSet<Sensor> Sensors { get; set; } = null!;

}