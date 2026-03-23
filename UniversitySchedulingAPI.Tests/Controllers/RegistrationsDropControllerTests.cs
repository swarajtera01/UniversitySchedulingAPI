using System;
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
    public class RegistrationsDropControllerTests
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

        #region Drop Success Scenarios

        [Fact]
        public async Task Drop_Succeeds_With_Valid_Request()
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
            var request = new DropRequest { StudentId = student.Id, RegistrationId = reg.Id };

            var result = await controller.Drop(request);

            Assert.IsType<OkResult>(result);

            // Verify status changed
            var updatedReg = await db.Registrations.FindAsync(reg.Id);
            Assert.Equal("Dropped", updatedReg.Status);
        }

        #endregion

        #region Drop Error - Not Found (404)

        [Fact]
        public async Task Drop_Returns_404_For_Invalid_Registration()
        {
            using var db = CreateDb();
            var student = db.Students.First();

            var controller = new RegistrationsController(db);
            var request = new DropRequest { StudentId = student.Id, RegistrationId = 9999 };

            var result = await controller.Drop(request);

            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            var problemDetails = Assert.IsType<ProblemDetails>(notFoundResult.Value);
            Assert.Equal("Registration not found", problemDetails.Title);
        }

        [Fact]
        public async Task Drop_Returns_404_When_Student_Mismatch()
        {
            using var db = CreateDb();
            var student1 = db.Students.First();
            var student2 = db.Students.Skip(1).FirstOrDefault() ?? new Student
            {
                StudentNumber = "S2000",
                FirstName = "Another",
                LastName = "Student",
                Email = "another@univ.edu",
                Status = "Active"
            };
            if (student2.Id == 0)
            {
                db.Students.Add(student2);
                await db.SaveChangesAsync();
            }

            var offering = db.ScheduledOfferings.First();
            var reg = new Registration
            {
                StudentId = student1.Id,
                ScheduledOfferingId = offering.Id,
                Status = "Enrolled",
                CreatedAt = DateTime.UtcNow
            };
            db.Registrations.Add(reg);
            await db.SaveChangesAsync();

            var controller = new RegistrationsController(db);
            var request = new DropRequest { StudentId = student2.Id, RegistrationId = reg.Id };

            var result = await controller.Drop(request);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Drop Error - Bad Request (400)

        [Fact]
        public async Task Drop_Returns_BadRequest_When_Already_Dropped()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering = db.ScheduledOfferings.First();

            var reg = new Registration
            {
                StudentId = student.Id,
                ScheduledOfferingId = offering.Id,
                Status = "Dropped",
                CreatedAt = DateTime.UtcNow
            };
            db.Registrations.Add(reg);
            await db.SaveChangesAsync();

            var controller = new RegistrationsController(db);
            var request = new DropRequest { StudentId = student.Id, RegistrationId = reg.Id };

            var result = await controller.Drop(request);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ProblemDetails>(badRequestResult.Value);
            Assert.Equal("Already dropped", problemDetails.Title);
        }

        #endregion
    }
}
