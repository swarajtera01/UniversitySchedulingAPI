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
    public class RegistrationsGetControllerTests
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

        #region GetRegistrations All Registrations Scenarios

        [Fact]
        public async Task GetRegistrations_Returns_All_Student_Registrations()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering1 = db.ScheduledOfferings.First();
            var offering2 = db.ScheduledOfferings.Skip(1).First();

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
            var result = await controller.GetRegistrations(student.Id);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var registrations = Assert.IsAssignableFrom<IEnumerable<dynamic>>(okResult.Value);
            var regList = registrations.ToList();

            Assert.Equal(2, regList.Count);
        }

        #endregion

        #region GetRegistrations Data Completeness Scenarios

        [Fact]
        public async Task GetRegistrations_Includes_Enrollment_Status()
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
            var result = await controller.GetRegistrations(student.Id);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var registrations = Assert.IsAssignableFrom<IEnumerable<dynamic>>(okResult.Value);
            var regList = registrations.ToList();

            Assert.Single(regList);
            var json = System.Text.Json.JsonSerializer.Serialize(regList[0]);
            Assert.Contains("Status", json);
            Assert.Contains("Course", json);
            Assert.Contains("Instructor", json);
            Assert.Contains("Enrolled", json);
        }

        #endregion

        #region GetRegistrations Empty Scenarios

        [Fact]
        public async Task GetRegistrations_Returns_Empty_For_Student_With_No_Registrations()
        {
            using var db = CreateDb();
            var student = db.Students.First();

            var controller = new RegistrationsController(db);
            var result = await controller.GetRegistrations(student.Id);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var registrations = Assert.IsAssignableFrom<IEnumerable<dynamic>>(okResult.Value);

            Assert.Empty(registrations);
        }

        #endregion
    }
}
