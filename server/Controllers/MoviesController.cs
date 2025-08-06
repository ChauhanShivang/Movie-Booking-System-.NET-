using Microsoft.AspNetCore.Authorization;  // Secure your APIs (auth, roles)
using Microsoft.AspNetCore.Mvc;   // Build REST APIs (HttpGet, HttpPost, ...)
using Microsoft.Extensions.Caching.Memory;    // Cache data in memory (faster performance)
using MongoDB.Driver;   // Connect and talk to MongoDB
using MovieBookingSystem.Data;   // DB context setup
using MovieBookingSystem.Models;    // C# models (Movie, User, etc.)
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MovieBookingSystem.Controllers
{
    [Route("api/[controller]")]         // Sets the base route like /api/movies
    [ApiController]                     // 	Enables API-specific features like auto validation, model binding, cleaner code
    public class MoviesController : ControllerBase       // Inherits from ControllerBase (which is like the minimal version of Controller, made for APIs — no views involved).
    {
        private readonly MongoDbContext _context;    // MongoDbContext -> Custom service to connect to MongoDB 
        private readonly IMemoryCache _cache;        // IMemoryCache -> Built-in .NET service to store stuff in memory

        public MoviesController(MongoDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        [HttpGet]
        public async Task<IActionResult> GetMovies(int pageNumber = 1, int pageSize = 10)
        {
            const string cacheKey = "moviesList";
            if (!_cache.TryGetValue(cacheKey, out List<Movie> movies))    // Checks if the movie list is already cached (like checking local RAM for a stored value). If not found, it goes to MongoDB and fetches everything:
            {
                movies = await _context.Movies.Find(_ => true).ToListAsync();

                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(5));

                _cache.Set(cacheKey, movies, cacheEntryOptions);


                // Stores the movie list in memory for 5 minutes, but the timer resets every time it’s accessed.
                // This reduces DB hits for frequent GET requests.
            }

            var paginatedMovies = movies.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            return Ok(new
            {
                TotalCount = movies.Count,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Movies = paginatedMovies
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovieById(string id)
        {
            var movie = await _context.Movies.Find(m => m.Id == id).FirstOrDefaultAsync();
            if (movie == null)
                return NotFound();
            return Ok(movie);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMovie(Movie movie)
        {
            await _context.Movies.InsertOneAsync(movie);
            _cache.Remove("moviesList"); // Invalidate cache
            return CreatedAtAction(nameof(GetMovies), new { id = movie.Id }, movie);
        }
    }
}