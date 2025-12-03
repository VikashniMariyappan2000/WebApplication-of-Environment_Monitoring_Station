using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;



namespace MonitoringStationAPI.Model
{
    public class Sensor{
        [Key][DatabaseGenerated(DatabaseGeneratedOption.Identity)] public required int id { get; set; }
        public required string name { get; set; }
        public required double[] values { get; set; }
        public required string unit { get; set; }
        public DateTime DateAndTime { get; set; }

        public Sensor(string name, double[] value, string unit)
        {
            this.name = name;
            values = value;
            this.unit = unit;
            DateAndTime = DateTime.UtcNow;
        }
    }
}
