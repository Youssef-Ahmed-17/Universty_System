using MongoDB.Driver;
using Universty_System.Data;
using Universty_System.Models;
using Universty_System.Services;

// Initialize Database Context
var context = new MongoDbContext();

// Initialize Services
var studentService = new StudentService(context);
var courseService = new CourseService(context);

// Methods to Display Data
void PrintStudents()
{
    Console.WriteLine("\n--> STUDENTS ");

    foreach (var student in studentService.GetAllStudents())
    {
        Console.WriteLine(
            $"ID: {student.Id} \n" +
            $"Name: {student.Name} \n" +
            $"Age: {student.Age} \n" + 
            $"Scores: {string.Join(", ", student.Score)} \n "
        );
    }
}

void PrintCourses()
{
    Console.WriteLine("\n--> COURSES ");

    foreach (var course in courseService.GetAllCourses())
    {
        Console.WriteLine(
            $"ID: {course.Id}\n" +
            $"Course: {course.CourseName}\n" +
            $"Student IDs: {string.Join(", ", course.StudentIds)} \n" +
            $"Scores: {string.Join(", ", course.Score)}\n"
        );
    }
}

void PrintAll()
{
    PrintStudents();
    PrintCourses();
}

try
{
    // 1. Clear Collections
    context.Students.DeleteMany(
        Builders<Student>.Filter.Empty
    );

    context.Courses.DeleteMany(
        Builders<Course>.Filter.Empty
    );

    Console.WriteLine("\n--> DATABASE CLEARED ");
 

    // 2. Create Students
    var students = new List<Student>
    {
        new Student { Id = 1, Name = "Ali", Age = 20 },
        new Student { Id = 2, Name = "Ahmed", Age = 21 },
        new Student { Id = 3, Name = "Omar", Age = 22 }
    };

    studentService.AddStudents(students);

    // 3. Create Courses
    var courses = new List<Course>
    {
        new Course
        {
            Id = 1,
            CourseName = "Database",
            StudentIds = new List<int> { 1, 2 }
        },

        new Course
        {
            Id = 2,
            CourseName = "C#",
            StudentIds = new List<int> { 1, 2 }
        },

        new Course
        {
            Id = 3,
            CourseName = "MongoDB",
            StudentIds = new List<int> { 1, 2 }
        }
    };

    courseService.AddCourses(courses);

    Console.WriteLine("\n--> AFTER INSERTING DOCUMENTS ");
    PrintAll();

    // 4. Delete One Document From Each Collection
    studentService.DeleteStudent(3);
    courseService.DeleteCourse(3);

    Console.WriteLine("\n--> AFTER DELETING ID 3 ");
    PrintAll();

    // 5. Add Score Array To At Least Two Documents
    studentService.AddScore(1, new List<int> { 10, 20, 30, 40 });
    studentService.AddScore(2, new List<int> { 10, 20, 30, 40 });

    courseService.AddScore(1, new List<int> { 10, 20, 30, 40 });
    courseService.AddScore(2, new List<int> { 10, 20, 30, 40 });

    Console.WriteLine("\n--> AFTER ADDING SCORE ARRAYS ");
    PrintAll();

    // 6. Insert Score According To ID
    studentService.InsertScoreAtPosition(1);
    studentService.InsertScoreAtPosition(2);

    courseService.InsertScoreAtPosition(1);
    courseService.InsertScoreAtPosition(2);

    Console.WriteLine("\n--> AFTER INSERTING SCORES BY POSITION ");
    PrintAll();

    // 7. Multiply Every Score By 20
    studentService.MultiplyAllScores();
    courseService.MultiplyAllScores();

    Console.WriteLine("\n--> AFTER MULTIPLYING SCORES BY 20 ");
    PrintAll();

    Console.WriteLine("\n--> PROGRAM FINISHED ");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
