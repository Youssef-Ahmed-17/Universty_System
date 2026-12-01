using MongoDB.Driver;
using Universty_System.Models;

namespace Universty_System.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext()
        {
            var client = new MongoClient(
                "mongodb://localhost:27017"
            );

            _database = client.GetDatabase("UniversityDB");
        }

        public IMongoCollection<Student> Students =>
            _database.GetCollection<Student>("Students");

        public IMongoCollection<Course> Courses =>
            _database.GetCollection<Course>("Courses");
    }
}
