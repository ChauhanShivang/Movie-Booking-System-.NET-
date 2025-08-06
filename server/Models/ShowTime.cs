public class ShowTime
{
    public string Id { get; set; } = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
    public DateTime StartTime { get; set; }
    public int AvailableSeats { get; set; }
    public decimal Price { get; set; }
}