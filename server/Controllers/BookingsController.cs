using Microsoft.AspNetCore.Mvc;    // Build REST APIs
using MongoDB.Driver;
using MovieBookingSystem.Data;
using MovieBookingSystem.Models;

namespace MovieBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly MongoDbContext _context;

        public BookingsController(MongoDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking(Booking booking)
        {
            // Since auth is removed, UserId is optional or could be removed from the model
            booking.BookingDate = DateTime.UtcNow;

            var movie = await _context.Movies
                .Find(m => m.Id == booking.MovieId)
                .FirstOrDefaultAsync();

            if (movie == null || movie.ShowTimes == null)
                return BadRequest("Movie not found or no showtimes available");

            var showTime = movie.ShowTimes.FirstOrDefault(s => s.Id == booking.ShowTimeId);
            if (showTime == null || showTime.AvailableSeats < booking.NumberOfSeats)
                return BadRequest("Invalid showtime or not enough seats available");

            await _context.Movies.UpdateOneAsync(
                m => m.Id == booking.MovieId && m.ShowTimes != null && m.ShowTimes.Any(s => s.Id == booking.ShowTimeId),
                Builders<Movie>.Update.Inc("ShowTimes.$.AvailableSeats", -booking.NumberOfSeats));

            await _context.Bookings.InsertOneAsync(booking);
            return Ok(booking);
        }

        [HttpGet]
        public async Task<IActionResult> GetBookings()
        {
            var bookings = await _context.Bookings.Find(_ => true).ToListAsync();
            return Ok(bookings);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookingById(string id)
        {
            var booking = await _context.Bookings.Find(b => b.Id == id).FirstOrDefaultAsync();
            if (booking == null)
                return NotFound();
            return Ok(booking);
        }
    }
}


