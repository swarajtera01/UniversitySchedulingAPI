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
    public class RegistrationsRegisterControllerTests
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

        #region Register Success Scenarios

        [Fact]
        public async Task Register_Succeeds_With_Valid_Request()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering = db.ScheduledOfferings.First(o => o.Status == "Open");

            var controller = new RegistrationsController(db);
            var request = new RegisterRequest { StudentId = student.Id, ScheduledOfferingId = offering.Id };

            var result = await controller.Register(request);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);

            // Verify registration was saved
            var savedReg = await db.Registrations
                .FirstOrDefaultAsync(r => r.StudentId == student.Id && r.ScheduledOfferingId == offering.Id);
            Assert.NotNull(savedReg);
            Assert.Equal("Enrolled", savedReg.Status);
        }

        #endregion

        #region Register Error - Not Found (404)

        [Fact]
        public async Task Register_Returns_404_For_Invalid_Student()
        {
            using var db = CreateDb();
            var offering = db.ScheduledOfferings.First();

            var controller = new RegistrationsController(db);
            var request = new RegisterRequest { StudentId = 9999, ScheduledOfferingId = offering.Id };

            var result = await controller.Register(request);

            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            var problemDetails = Assert.IsType<ProblemDetails>(notFoundResult.Value);
            Assert.Equal("Student not found", problemDetails.Title);
        }

        [Fact]
        public async Task Register_Returns_404_For_Invalid_Offering()
        {
            using var db = CreateDb();
            var student = db.Students.First();

            var controller = new RegistrationsController(db);
            var request = new RegisterRequest { StudentId = student.Id, ScheduledOfferingId = 9999 };

            var result = await controller.Register(request);

            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            var problemDetails = Assert.IsType<ProblemDetails>(notFoundResult.Value);
            Assert.Equal("Offering not found", problemDetails.Title);
        }

        #endregion

        #region Register Error - Bad Request (400)

        [Fact]
        public async Task Register_Returns_BadRequest_When_Offering_Closed()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering = db.ScheduledOfferings.First();
            offering.Status = "Closed";
            await db.SaveChangesAsync();

            var controller = new RegistrationsController(db);
            var request = new RegisterRequest { StudentId = student.Id, ScheduledOfferingId = offering.Id };

            var result = await controller.Register(request);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ProblemDetails>(badRequestResult.Value);
            Assert.Equal("Registration closed for offering", problemDetails.Title);
        }

        [Fact]
        public async Task Register_Returns_BadRequest_When_Registration_Period_Closed()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering = db.ScheduledOfferings.Include(o => o.Term).First();

            // Set registration period to past
            offering.Term.RegistrationClose = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));
            await db.SaveChangesAsync();

            var controller = new RegistrationsController(db);
            var request = new RegisterRequest { StudentId = student.Id, ScheduledOfferingId = offering.Id };

            var result = await controller.Register(request);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ProblemDetails>(badRequestResult.Value);
            Assert.Equal("Registration closed for term", problemDetails.Title);
        }

        [Fact]
        public async Task Register_Returns_BadRequest_When_Registration_Not_Yet_Open()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering = db.ScheduledOfferings.Include(o => o.Term).First();

            // Set registration period to future
            offering.Term.RegistrationOpen = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
            offering.Term.RegistrationClose = DateOnly.FromDateTime(DateTime.Today.AddDays(30));
            await db.SaveChangesAsync();

            var controller = new RegistrationsController(db);
            var request = new RegisterRequest { StudentId = student.Id, ScheduledOfferingId = offering.Id };

            var result = await controller.Register(request);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ProblemDetails>(badRequestResult.Value);
            Assert.Equal("Registration closed for term", problemDetails.Title);
        }

        #endregion

        #region Register Error - Conflict (409)

        [Fact]
        public async Task Register_Returns_Conflict_When_Capacity_Reached()
        {
            using var db = CreateDb();
            var offering = db.ScheduledOfferings.First();
            offering.Capacity = 1;
            await db.SaveChangesAsync();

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

            // Register first student
            var reg1 = new Registration
            {
                StudentId = student1.Id,
                ScheduledOfferingId = offering.Id,
                Status = "Enrolled",
                CreatedAt = DateTime.UtcNow
            };
            db.Registrations.Add(reg1);
            await db.SaveChangesAsync();

            // Try to register second student
            var controller = new RegistrationsController(db);
            var request = new RegisterRequest { StudentId = student2.Id, ScheduledOfferingId = offering.Id };

            var result = await controller.Register(request);

            var conflictResult = Assert.IsType<ConflictObjectResult>(result);
            var problemDetails = Assert.IsType<ProblemDetails>(conflictResult.Value);
            Assert.Equal("Capacity reached", problemDetails.Title);
        }

        [Fact]
        public async Task Register_Returns_Conflict_For_Duplicate_Registration()
        {
            using var db = CreateDb();
            var student = db.Students.First();
            var offering = db.ScheduledOfferings.First();

            // Create first registration
            var reg = new Registration
            {
                StudentId = student.Id,
                ScheduledOfferingId = offering.Id,
                Status = "Enrolled",
                CreatedAt = DateTime.UtcNow
            };
            db.Registrations.Add(reg);
            await db.SaveChangesAsync();

            // Try to register again
            var controller = new RegistrationsController(db);
            var request = new RegisterRequest { StudentId = student.Id, ScheduledOfferingId = offering.Id };

            var result = await controller.Register(request);

            var conflictResult = Assert.IsType<ConflictObjectResult>(result);
            var problemDetails = Assert.IsType<ProblemDetails>(conflictResult.Value);
            Assert.Equal("Duplicate registration", problemDetails.Title);
        }

        #endregion
    }
}
