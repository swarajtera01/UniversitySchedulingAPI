using UniversitySchedulingAPI.Models;

namespace UniversitySchedulingAPI.Data
{
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext db)
        {
            if (db.SubjectAreas.Any()) return;

            var cs = new SubjectArea { Code = "CS", Name = "Computer Science" };
            var eng = new SubjectArea { Code = "ENG", Name = "English" };

            db.SubjectAreas.AddRange(cs, eng);

            var course1 = new Course { SubjectArea = cs, Number = "101", Title = "Intro to Programming", Description = "Learn programming.", Credits = 3, IsActive = true };
            var course2 = new Course { SubjectArea = cs, Number = "201", Title = "Data Structures", Description = "Study data structures.", Credits = 3, IsActive = true };
            var course3 = new Course { SubjectArea = eng, Number = "101", Title = "English Literature", Description = "Intro to lit.", Credits = 3, IsActive = true };

            db.Courses.AddRange(course1, course2, course3);

            var term = new Term { Name = "Fall 2026", StartDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(-1)), EndDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(3)), RegistrationOpen = DateOnly.FromDateTime(DateTime.Today.AddMonths(-2)), RegistrationClose = DateOnly.FromDateTime(DateTime.Today.AddMonths(2)) };
            db.Terms.Add(term);

            var instructor = new Instructor { EmployeeNumber = "I100", FirstName = "Ada", LastName = "Lovelace", Email = "ada@univ.edu" };
            db.Instructors.Add(instructor);

            var student = new Student { StudentNumber = "S1000", FirstName = "Alice", LastName = "Smith", Email = "alice@univ.edu", Status = "Active" };
            db.Students.Add(student);

            var offering = new ScheduledOffering { Course = course1, Term = term, Section = "A", Instructor = instructor, Capacity = 30, Status = "Open", Modality = "InPerson" };
            db.ScheduledOfferings.Add(offering);

            var meeting = new Meeting { ScheduledOffering = offering, DayOfWeek = DayOfWeek.Monday, StartTime = TimeOnly.Parse("09:00"), EndTime = TimeOnly.Parse("10:15"), Location = "Room 101" };
            db.Meetings.Add(meeting);

            var offering2 = new ScheduledOffering { Course = course2, Term = term, Section = "B", Instructor = instructor, Capacity = 2, Status = "Open", Modality = "Online" };
            db.ScheduledOfferings.Add(offering2);
            db.Meetings.Add(new Meeting { ScheduledOffering = offering2, DayOfWeek = DayOfWeek.Wednesday, StartTime = TimeOnly.Parse("11:00"), EndTime = TimeOnly.Parse("12:15"), Location = "Zoom" });

            // another student
            var student2 = new Student { StudentNumber = "S1001", FirstName = "Bob", LastName = "Jones", Email = "bob@univ.edu", Status = "Active" };
            db.Students.Add(student2);

            db.SaveChanges();
        }
    }
}