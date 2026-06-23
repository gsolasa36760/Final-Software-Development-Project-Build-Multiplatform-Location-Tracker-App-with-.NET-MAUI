using SQLite;

namespace LocationTrackerApp
{
    public class DatabaseService
    {
        SQLiteAsyncConnection? _database;

        async Task Init()
        {
            if (_database != null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "MyLocations.db");
            _database = new SQLiteAsyncConnection(dbPath);
            await _database.CreateTableAsync<LocationData>();
        }

        public async Task AddLocationAsync(double lat, double lng)
        {
            await Init();
            if (_database == null)
                throw new InvalidOperationException("Database not initialized.");
            var location = new LocationData
            {
                Latitude = lat,
                Longitude = lng,
                Timestamp = DateTime.Now
            };
            await _database.InsertAsync(location);
        }

        public async Task<List<LocationData>> GetLocationsAsync()
        {
            await Init();
            if (_database == null)
                throw new InvalidOperationException("Database not initialized.");
            return await _database.Table<LocationData>().ToListAsync();
        }
    }
}