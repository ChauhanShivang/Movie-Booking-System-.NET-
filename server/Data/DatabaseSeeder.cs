using MongoDB.Driver;
using MovieBookingSystem.Data;
using MovieBookingSystem.Models;
using Newtonsoft.Json; // Ensure this using directive is present
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MovieBookingSystem
{
    public class DatabaseSeeder
    {
        private readonly MongoDbContext _context;

        public DatabaseSeeder(MongoDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Seed Movies
            if (!_context.Movies.AsQueryable().Any())
            {
                var movies = LoadSeedData<Movie>("Data/movies.json");
                await _context.Movies.InsertManyAsync(movies);
            }
        }

        private List<T> LoadSeedData<T>(string filePath)
        {
            var jsonData = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<List<T>>(jsonData);
        }
    }
}

