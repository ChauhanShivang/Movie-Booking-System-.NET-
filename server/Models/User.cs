using MongoDB.Bson; // For ObjectId

namespace MovieBookingSystem.Models
{
    public class User
    {
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString(); // From MongoDB's C# driver (MongoDB.Bson namespace). It generates a new unique ID
        public string? Email { get; set; }
        public string? PasswordHash { get; set; }
        public string? Role { get; set; }
    }
}