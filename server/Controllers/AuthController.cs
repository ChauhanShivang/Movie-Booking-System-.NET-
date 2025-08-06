using Microsoft.AspNetCore.Mvc;    // Build REST APIs
using MovieBookingSystem.Services;
using MovieBookingSystem.Data; 
using MovieBookingSystem.Models;
using MongoDB.Driver;

namespace MovieBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly MongoDbContext _context; // Change MovieContext to MongoDbContext

        public AuthController(IAuthService authService, MongoDbContext context) // Modify the constructor to accept MongoDbContext
        {
            _authService = authService;    // Your custom service that handles logic for registration and login
            _context = context; // Initialize the context (The service that connects to MongoDB)
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterDto userDto)       // DTO (Data Transfer Object) — a simple C# class used to transfer registration data.
        {
            var token = await _authService.Register(userDto);
            return Ok(new { token });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginDto userDto)
        {
            var token = await _authService.Login(userDto);
            return Ok(new { token });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovie(string id)
        {
            var filter = Builders<Movie>.Filter.Eq(m => m.Id, id);
            var movie = await _context.Movies.Find(filter).FirstOrDefaultAsync();
            if (movie == null)
                return NotFound();
            return Ok(movie);
        }
    }
}
