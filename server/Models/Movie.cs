namespace MovieBookingSystem.Models
{
    public class Movie
    {
        public string Id { get; set; } = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        public string? Title { get; set; }
        public string? Genre { get; set; }
        public int Duration { get; set; }
        public List<ShowTime>? ShowTimes { get; set; }
    }

    public class ShowTime
    {
        public string Id { get; set; } = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        public DateTime StartTime { get; set; }
        public int AvailableSeats { get; set; }
        public decimal Price { get; set; }
    }
}