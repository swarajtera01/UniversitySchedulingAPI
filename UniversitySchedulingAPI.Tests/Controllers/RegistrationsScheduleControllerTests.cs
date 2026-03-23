using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversitySchedulingAPI.Controllers;
using UniversitySchedulingAPI.Data;
using UniversitySchedulingAPI.Models;
using Xunit;

namespace UniversitySchedulingAPI.Tests.Controllers
{
    public class RegistrationsScheduleControllerTests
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

        #region GetSchedule Empty Scenarios

        [Fact]
        public async Task GetSchedule_Returns_Empty_For_Student_With_No_Enrollments()
        {
            using var db = CreateDb();
            var student = db.Students.First();

            var controller = new RegistrationsController(db);
            var result = await controller.GetSchedule(student.Id);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var schedule = Assert.IsAssignableFrom<IEnumerable<dynamic>>(okResult.Value);

            Assert.Empty(schedule);
        }

        #endregion

        #region GetSchedule Filter Scenarios

        [Fact]
        public async Task GetSchedule_Returns_Enrolled_Courses_Only()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering1 = db.ScheduledOfferings.First();
            var offering2 = db.ScheduledOfferings.Skip(1).First();

            // Add one enrolled, one dropped
            var reg1 = new Registration
            {
                StudentId = student.Id,
                ScheduledOfferingId = offering1.Id,
                Status = "Enrolled",
                CreatedAt = DateTime.UtcNow
            };
            var reg2 = new Registration
            {
                StudentId = student.Id,
                ScheduledOfferingId = offering2.Id,
                Status = "Dropped",
                CreatedAt = DateTime.UtcNow
            };
            db.Registrations.AddRange(reg1, reg2);
            await db.SaveChangesAsync();

            var controller = new RegistrationsController(db);
            var result = await controller.GetSchedule(student.Id);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var schedule = Assert.IsAssignableFrom<IEnumerable<dynamic>>(okResult.Value);
            var scheduleList = schedule.ToList();

            Assert.Single(scheduleList);
            var json = System.Text.Json.JsonSerializer.Serialize(scheduleList[0]);
            Assert.Contains("OfferingId", json);
        }

        #endregion

        #region GetSchedule Data Completeness Scenarios

        [Fact]
        public async Task GetSchedule_Returns_Complete_Course_Details()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering = db.ScheduledOfferings.First();

            var reg = new Registration
            {
                StudentId = student.Id,
                ScheduledOfferingId = offering.Id,
                Status = "Enrolled",
                CreatedAt = DateTime.UtcNow
            };
            db.Registrations.Add(reg);
            await db.SaveChangesAsync();

            var controller = new RegistrationsController(db);
            var result = await controller.GetSchedule(student.Id);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var schedule = Assert.IsAssignableFrom<IEnumerable<dynamic>>(okResult.Value);
            var scheduleList = schedule.ToList();

            Assert.Single(scheduleList);
            var json = System.Text.Json.JsonSerializer.Serialize(scheduleList[0]);
            Assert.Contains("Id", json);
            Assert.Contains("Course", json);
            Assert.Contains("Section", json);
            Assert.Contains("OfferingId", json);
            Assert.Contains("Instructor", json);
            Assert.Contains("Meetings", json);
        }

        [Fact]
        public async Task GetSchedule_Includes_Meeting_Times()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering = db.ScheduledOfferings.Include(o => o.Meetings).First();

            var reg = new Registration
            {
                StudentId = student.Id,
                ScheduledOfferingId = offering.Id,
                Status = "Enrolled",
                CreatedAt = DateTime.UtcNow
            };
            db.Registrations.Add(reg);
            await db.SaveChangesAsync();

            var controller = new RegistrationsController(db);
            var result = await controller.GetSchedule(student.Id);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var schedule = Assert.IsAssignableFrom<IEnumerable<dynamic>>(okResult.Value);
            var scheduleList = schedule.ToList();

            Assert.Single(scheduleList);
            var json = System.Text.Json.JsonSerializer.Serialize(scheduleList[0]);
            Assert.Contains("Meetings", json);
            Assert.Contains("DayOfWeek", json);
        }

        #endregion
    }
}
