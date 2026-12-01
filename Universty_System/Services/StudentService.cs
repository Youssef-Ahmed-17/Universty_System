using MongoDB.Driver;
using Universty_System.Data;
using Universty_System.Models;

namespace Universty_System.Services
{
    public class StudentService
    {
        private readonly IMongoCollection<Student> _students;

        public StudentService(MongoDbContext context)
        {
            _students = context.Students;
        }

        // 1. Create
        public void AddStudents(List<Student> students)
        {
            _students.InsertMany(students);
        }

        // 2. Read
        public List<Student> GetAllStudents()
        {
            return _students.Find(_ => true).ToList();
        }

        // 3. Delete
        public void DeleteStudent(int id)
        {
            var filter = Builders<Student>.Filter
                .Eq(s => s.Id, id);

            _students.DeleteOne(filter);
        }

        // 4. Update Score Array
        public void AddScore(int id, List<int> scores)
        {
            var filter = Builders<Student>.Filter
                .Eq(s => s.Id, id);

            var update = Builders<Student>.Update
                .Set(s => s.Score, scores);

            _students.UpdateOne(filter, update);
        }

        public void InsertScoreAtPosition(int id)
        {
            var student = _students
                .Find(s => s.Id == id)
                .FirstOrDefault();

            if (student == null)
                return;

            if (student.Score == null)
                student.Score = new List<int>();

            if (id == 1)
            {
                student.Score.Insert(2, 5);
            }
            else
            {
                student.Score.Insert(3, 6);
            }

            var filter = Builders<Student>.Filter
                .Eq(s => s.Id, id);

            var update = Builders<Student>.Update
                .Set(s => s.Score, student.Score);

            _students.UpdateOne(filter, update);
        }

        public void MultiplyAllScores()
        {
            var students = _students.Find(_ => true).ToList();

            foreach (var student in students)
            {
                var newScores = student.Score
                    .Select(score => score * 20)
                    .ToList();

                var filter = Builders<Student>.Filter
                    .Eq(s => s.Id, student.Id);

                var update = Builders<Student>.Update
                    .Set(s => s.Score, newScores);

                _students.UpdateOne(filter, update);
            }
        }
    }
}
