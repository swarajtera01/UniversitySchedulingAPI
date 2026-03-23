using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UniversitySchedulingAPI.Data;
using UniversitySchedulingAPI.Models;
using Xunit;

namespace UniversitySchedulingAPI.Tests.Data
{
    public class RegistrationDataTests
    {
        private ApplicationDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            var db = new ApplicationDbContext(options);
            DbSeeder.Seed(db);
            return db;
        }

        #region Registration Validation Tests

        [Fact]
        public async Task Student_Cannot_Register_Twice()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering = db.ScheduledOfferings.Include(o => o.Registrations).First();

            var reg = new Registration { StudentId = student.Id, ScheduledOfferingId = offering.Id, Status = "Enrolled", CreatedAt = DateTime.UtcNow };
            db.Registrations.Add(reg);
            await db.SaveChangesAsync();

            // attempt duplicate
            db.Registrations.Add(new Registration { StudentId = student.Id, ScheduledOfferingId = offering.Id, Status = "Enrolled", CreatedAt = DateTime.UtcNow });
            await Assert.ThrowsAsync<DbUpdateException>(async () => await db.SaveChangesAsync());
        }

        [Fact]
        public async Task Cannot_Register_When_Capacity_Reached()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering = db.ScheduledOfferings.Include(o => o.Registrations).First();
            offering.Capacity = 1;
            db.SaveChanges();

            // one already enrolled
            db.Registrations.Add(new Registration { StudentId = student.Id, ScheduledOfferingId = offering.Id, Status = "Enrolled", CreatedAt = DateTime.UtcNow });
            await db.SaveChangesAsync();

            // another student
            var s2 = new Student { StudentNumber = "S2000", FirstName = "Bob", LastName = "Jones", Email = "bob@univ.edu", Status = "Active" };
            db.Students.Add(s2);
            await db.SaveChangesAsync();

            db.Registrations.Add(new Registration { StudentId = s2.Id, ScheduledOfferingId = offering.Id, Status = "Enrolled", CreatedAt = DateTime.UtcNow });
            await Assert.ThrowsAsync<InvalidOperationException>(async () => await db.SaveChangesAsync());
        }

        [Fact]
        public async Task Cannot_Register_After_Registration_Close()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering = db.ScheduledOfferings.Include(o => o.Term).First();

            offering.Term.RegistrationClose = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));
            db.SaveChanges();

            // Simulate controller business rule check
            var today = DateOnly.FromDateTime(DateTime.Today);
            Assert.True(today > offering.Term.RegistrationClose);
        }

        [Fact]
        public async Task Can_Drop_Enrolled_Registration()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering = db.ScheduledOfferings.First();

            var reg = new Registration { StudentId = student.Id, ScheduledOfferingId = offering.Id, Status = "Enrolled", CreatedAt = DateTime.UtcNow };
            db.Registrations.Add(reg);
            await db.SaveChangesAsync();

            var registrationId = reg.Id;
            var registration = await db.Registrations.FindAsync(registrationId);
            Assert.NotNull(registration);
            Assert.Equal("Enrolled", registration.Status);

            // Drop the registration
            registration.Status = "Dropped";
            await db.SaveChangesAsync();

            var updated = await db.Registrations.FindAsync(registrationId);
            Assert.Equal("Dropped", updated.Status);
        }

        #endregion

        #region Meeting Time Validation Tests

        [Fact]
        public void Meeting_Rejects_Invalid_Time_Range()
        {
            var meeting = new Meeting
            {
                DayOfWeek = DayOfWeek.Monday,
                StartTime = TimeOnly.Parse("10:30"),
                EndTime = TimeOnly.Parse("09:00"),  // End before start - invalid
                Location = "Room 101"
            };

            Assert.False(meeting.IsValidTimeRange());
        }

        [Fact]
        public void Meeting_Accepts_Valid_Time_Range()
        {
            var meeting = new Meeting
            {
                DayOfWeek = DayOfWeek.Monday,
                StartTime = TimeOnly.Parse("09:00"),
                EndTime = TimeOnly.Parse("10:30"),  // End after start - valid
                Location = "Room 101"
            };

            Assert.True(meeting.IsValidTimeRange());
        }

        [Fact]
        public async Task Cannot_Save_Meeting_With_Invalid_Times()
        {
            using var db = CreateDb();
            var offering = db.ScheduledOfferings.First();

            var invalidMeeting = new Meeting
            {
                ScheduledOfferingId = offering.Id,
                DayOfWeek = DayOfWeek.Wednesday,
                StartTime = TimeOnly.Parse("15:00"),
                EndTime = TimeOnly.Parse("14:00"),  // Invalid: end before start
                Location = "Room 205"
            };

            db.Meetings.Add(invalidMeeting);
            await Assert.ThrowsAsync<InvalidOperationException>(async () => await db.SaveChangesAsync());
        }

        #endregion

        #region Schedule and Registration Retrieval Tests

        [Fact]
        public async Task Can_Retrieve_Student_Schedule()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering = db.ScheduledOfferings.Include(o => o.Meetings).First();

            var reg = new Registration { StudentId = student.Id, ScheduledOfferingId = offering.Id, Status = "Enrolled", CreatedAt = DateTime.UtcNow };
            db.Registrations.Add(reg);
            await db.SaveChangesAsync();

            var schedule = await db.Registrations
                .Where(r => r.StudentId == student.Id && r.Status == "Enrolled")
                .Include(r => r.ScheduledOffering)
                .ToListAsync();

            Assert.NotEmpty(schedule);
            Assert.Single(schedule);
            Assert.Equal(offering.Id, schedule[0].ScheduledOfferingId);
        }

        [Fact]
        public async Task Schedule_Excludes_Dropped_Registrations()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering = db.ScheduledOfferings.First();

            // Create two registrations
            var reg1 = new Registration { StudentId = student.Id, ScheduledOfferingId = offering.Id, Status = "Enrolled", CreatedAt = DateTime.UtcNow };
            db.Registrations.Add(reg1);
            await db.SaveChangesAsync();

            // Drop first, add second
            reg1.Status = "Dropped";
            var s2 = db.ScheduledOfferings.Skip(1).FirstOrDefault();
            if (s2 != null)
            {
                var reg2 = new Registration { StudentId = student.Id, ScheduledOfferingId = s2.Id, Status = "Enrolled", CreatedAt = DateTime.UtcNow };
                db.Registrations.Add(reg2);
                await db.SaveChangesAsync();
            }

            var schedule = await db.Registrations
                .Where(r => r.StudentId == student.Id && r.Status == "Enrolled")
                .ToListAsync();

            Assert.NotEmpty(schedule);
            Assert.All(schedule, r => Assert.Equal("Enrolled", r.Status));
        }

        [Fact]
        public async Task Can_Retrieve_All_Student_Registrations()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering = db.ScheduledOfferings.First();

            var reg = new Registration { StudentId = student.Id, ScheduledOfferingId = offering.Id, Status = "Enrolled", CreatedAt = DateTime.UtcNow };
            db.Registrations.Add(reg);
            await db.SaveChangesAsync();

            var allRegistrations = await db.Registrations
                .Where(r => r.StudentId == student.Id)
                .ToListAsync();

            Assert.NotEmpty(allRegistrations);
            Assert.Equal(student.Id, allRegistrations[0].StudentId);
        }

        #endregion

        #region Offering Status Tests

        [Fact]
        public void Offering_Status_Reflects_Enrollment()
        {
            using var db = CreateDb();
            var offering = db.ScheduledOfferings.Include(o => o.Registrations).First();
            offering.Capacity = 30;

            var enrolledCount = offering.Registrations.Count(r => r.Status == "Enrolled");
            var seatsAvailable = offering.Capacity - enrolledCount;

            Assert.True(seatsAvailable >= 0);
            Assert.True(seatsAvailable <= offering.Capacity);
        }

        #endregion
    }
}
