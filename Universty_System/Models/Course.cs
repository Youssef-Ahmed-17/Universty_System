using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Universty_System.Models
{
    public class Course
    {
        [BsonId]
        public int Id { get; set; }

        [BsonElement("CourseName")]
        public string CourseName { get; set; } = "";

        [BsonElement("StudentIds")]
        public List<int> StudentIds { get; set; } = new();

        public List<int> Score { get; set; } = new();
    }
}
