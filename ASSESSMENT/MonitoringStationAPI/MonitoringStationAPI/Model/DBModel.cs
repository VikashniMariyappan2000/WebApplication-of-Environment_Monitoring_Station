using MongoDB.Driver;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace MonitoringStationAPI.Data;

public class DBModel
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }
    public string Name { get; set; }
    public double[] Value { get; set; }
    public string Unit { get; set; }
    public DateTime Timestamp { get; set; }
    public DBModel(string name, double[] readings, string unit){
        Id = ObjectId.GenerateNewId().ToString();
        Name = name;
        Value = readings;
        Unit = unit;
         Timestamp = DateTime.UtcNow;
    }
}
