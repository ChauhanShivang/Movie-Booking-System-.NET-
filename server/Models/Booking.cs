namespace MovieBookingSystem.Models
{
    public class Booking
    {
        public string Id { get; set; } = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        public string? UserId { get; set; } // Optional now
        public string MovieId { get; set; } = string.Empty; // Initialize with a default value
        public string ShowTimeId { get; set; } = string.Empty; // Initialize with a default value
        public int NumberOfSeats { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime BookingDate { get; set; }
    }
}
