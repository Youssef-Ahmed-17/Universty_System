using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Universty_System.Models
{
    public class Student
    {
        [BsonId]
        public int Id { get; set; }

        [BsonElement("Name")]
        public string Name { get; set; } = "";

        [BsonElement("Age")]
        public int Age { get; set; }

        [BsonElement("Score")]
        public List<int> Score { get; set; } = new();
    }
}
