using MongoDB.Driver;
using MovieBookingSystem.Models; // For User, Movie, Booking

namespace MovieBookingSystem.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration configuration)
        {
            var client = new MongoClient(configuration.GetConnectionString("MongoDb"));
            _database = client.GetDatabase("MovieBookingDb");
        }

        public IMongoCollection<User> Users => _database.GetCollection<User>("Users");
        public IMongoCollection<Movie> Movies => _database.GetCollection<Movie>("Movies");
        public IMongoCollection<Booking> Bookings => _database.GetCollection<Booking>("Bookings");
    }
}