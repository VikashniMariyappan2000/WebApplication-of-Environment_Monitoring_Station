namespace MonitoringStationAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
public class DatabaseService
{
    // private readonly MongoConfig _mongo;

    private readonly IMongoCollection<DBModel> _sensorDataCollection;

    public DatabaseService(MongoConfig mongoConfig)
    {
       _sensorDataCollection = mongoConfig.MyEntities;
    }

    public async Task<DBModel> InsertOneAsync(DBModel document)
    {
        await _sensorDataCollection.InsertOneAsync(document);
        return document;
    }


     public async Task<ActionResult<IEnumerable<DBModel>>> FindByNameAsync(string sensorName) =>
        await _sensorDataCollection.Find(s => s.Name == sensorName).ToListAsync();
}
