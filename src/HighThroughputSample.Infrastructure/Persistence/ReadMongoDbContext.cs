using MongoDB.Driver;

namespace HighThroughputSample.Infrastructure.Persistence;

public class ReadMongoDbContext
{
    private readonly IMongoDatabase _database;

    public ReadMongoDbContext(string connectionString, string databaseName)
    {
        var settings = MongoClientSettings.FromConnectionString(connectionString);
        settings.ReadPreference = ReadPreference.SecondaryPreferred; // Prefer secondaries for reads

        var client = new MongoClient(settings);
        _database = client.GetDatabase(databaseName);
    }

    public IMongoCollection<T> GetCollection<T>(string name)
    {
        return _database.GetCollection<T>(name);
    }
}
