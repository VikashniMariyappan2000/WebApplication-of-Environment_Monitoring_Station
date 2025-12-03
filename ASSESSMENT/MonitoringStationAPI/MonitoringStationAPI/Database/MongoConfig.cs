using MongoDB.Driver;
using Microsoft.Extensions.Options;

namespace MonitoringStationAPI.Data;
public class MongoConfig
{
    private readonly IMongoDatabase _database;

    public MongoConfig(IOptions<MongoDBSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        _database = client.GetDatabase(settings.Value.DatabaseName);
    }

    public IMongoCollection<DBModel> MyEntities => _database.GetCollection<DBModel>("sensordata");
}
