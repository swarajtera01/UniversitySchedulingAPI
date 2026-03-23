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
    public class OfferingsControllerTests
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

        #region GetOfferings Tests

        [Fact]
        public async Task GetOfferings_Returns_All_Offerings_With_Valid_Data()
        {
            using var db = CreateDb();
            var controller = new OfferingsController(db);

            var result = await controller.GetOfferings();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var offerings = Assert.IsAssignableFrom<IEnumerable<dynamic>>(okResult.Value);
            var offeringList = offerings.ToList();

            Assert.NotEmpty(offeringList);
            // Verify structure by converting to JSON and checking for expected fields
            Assert.All(offeringList, o =>
            {
                var json = System.Text.Json.JsonSerializer.Serialize(o);
                Assert.Contains("Id", json);
                Assert.Contains("Course", json);
                Assert.Contains("Instructor", json);
                Assert.Contains("Capacity", json);
                Assert.Contains("Enrolled", json);
                Assert.Contains("Status", json);
            });
        }

        [Fact]
        public async Task GetOfferings_Returns_Correct_Enrollment_Count()
        {
            using var db = CreateDb();
            var offering = db.ScheduledOfferings.First();
            var student = db.Students.First();

            // Register student
            var reg = new Registration
            {
                StudentId = student.Id,
                ScheduledOfferingId = offering.Id,
                Status = "Enrolled",
                CreatedAt = DateTime.UtcNow
            };
            db.Registrations.Add(reg);
            await db.SaveChangesAsync();

            var controller = new OfferingsController(db);
            var result = await controller.GetOfferings();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var offerings = Assert.IsAssignableFrom<IEnumerable<dynamic>>(okResult.Value).ToList();

            // Find by checking the JSON representation
            var json = System.Text.Json.JsonSerializer.Serialize(offerings);
            Assert.Contains($"\"Enrolled\":1", json);
        }

        #endregion

        #region GetOffering Tests

        [Fact]
        public async Task GetOffering_Returns_Single_Offering_Details()
        {
            using var db = CreateDb();
            var offering = db.ScheduledOfferings.First();
            var controller = new OfferingsController(db);

            var result = await controller.GetOffering(offering.Id);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedJson = System.Text.Json.JsonSerializer.Serialize(okResult.Value);

            Assert.NotNull(returnedJson);
            Assert.Contains("Id", returnedJson);
            Assert.Contains("Course", returnedJson);
        }

        [Fact]
        public async Task GetOffering_Returns_404_For_Invalid_Id()
        {
            using var db = CreateDb();
            var controller = new OfferingsController(db);

            var result = await controller.GetOffering(9999);

            Assert.IsType<NotFoundResult>(result);
        }

        #endregion

        #region GetOfferingAdmin Tests

        [Fact]
        public async Task GetOfferingAdmin_Returns_Offering_With_All_Registrations()
        {
            using var db = CreateDb();
            var offering = db.ScheduledOfferings.First();
            var student = db.Students.First();

            var reg = new Registration
            {
                StudentId = student.Id,
                ScheduledOfferingId = offering.Id,
                Status = "Enrolled",
                CreatedAt = DateTime.UtcNow
            };
            db.Registrations.Add(reg);
            await db.SaveChangesAsync();

            var controller = new OfferingsController(db);
            var result = await controller.GetOfferingAdmin(offering.Id);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedJson = System.Text.Json.JsonSerializer.Serialize(okResult.Value);

            Assert.NotNull(returnedJson);
            Assert.Contains("Id", returnedJson);
            Assert.Contains("Enrolled", returnedJson);
            Assert.Contains("Registrations", returnedJson);
        }

        [Fact]
        public async Task GetOfferingAdmin_Returns_Correct_Seats_Available()
        {
            using var db = CreateDb();
            var offering = db.ScheduledOfferings.First();
            offering.Capacity = 5;
            var student = db.Students.First();

            var reg = new Registration
            {
                StudentId = student.Id,
                ScheduledOfferingId = offering.Id,
                Status = "Enrolled",
                CreatedAt = DateTime.UtcNow
            };
            db.Registrations.Add(reg);
            await db.SaveChangesAsync();

            var controller = new OfferingsController(db);
            var result = await controller.GetOfferingAdmin(offering.Id);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedJson = System.Text.Json.JsonSerializer.Serialize(okResult.Value);

            Assert.NotNull(returnedJson);
            Assert.Contains("SeatsAvailable", returnedJson);
            Assert.Contains("\"SeatsAvailable\":4", returnedJson);
        }

        #endregion
    }
}
