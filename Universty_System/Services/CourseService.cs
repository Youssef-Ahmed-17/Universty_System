using MongoDB.Driver;
using Universty_System.Data;
using Universty_System.Models;

namespace Universty_System.Services
{
    public class CourseService
    {
        private readonly IMongoCollection<Course> _courses;

        public CourseService(MongoDbContext context)
        {
            _courses = context.Courses;
        }

        // 1. Create
        public void AddCourses(List<Course> courses)
        {
            _courses.InsertMany(courses);
        }

        // 2. Read
        public List<Course> GetAllCourses()
        {
            return _courses.Find(_ => true).ToList();
        }

        // 3. Delete
        public void DeleteCourse(int id)
        {
            var filter = Builders<Course>.Filter
                .Eq(c => c.Id, id);

            _courses.DeleteOne(filter);
        }

        // 4. Update Score
        public void AddScore(int id, List<int> scores)
        {
            var filter = Builders<Course>.Filter
                .Eq(c => c.Id, id);

            var update = Builders<Course>.Update
                .Set(c => c.Score, scores);

            _courses.UpdateOne(filter, update);
        }


        public void InsertScoreAtPosition(int id)
        {
            var course = _courses
                .Find(c => c.Id == id)
                .FirstOrDefault();

            if (course == null)
                return;

            if (course.Score == null)
                course.Score = new List<int>();

            if (id == 1)
                course.Score.Insert(2, 5);
            else
                course.Score.Insert(3, 6);

            var filter = Builders<Course>.Filter
                .Eq(c => c.Id, id);

            var update = Builders<Course>.Update
                .Set(c => c.Score, course.Score);

            _courses.UpdateOne(filter, update);
        }

        public void MultiplyAllScores()
        {
            var courses = _courses.Find(_ => true).ToList();

            foreach (var course in courses)
            {
                var newScores = course.Score
                    .Select(score => score * 20)
                    .ToList();

                var filter = Builders<Course>.Filter
                    .Eq(c => c.Id, course.Id);

                var update = Builders<Course>.Update
                    .Set(c => c.Score, newScores);

                _courses.UpdateOne(filter, update);
            }
        }
    }
}
