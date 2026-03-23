using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversitySchedulingAPI.Data;
using UniversitySchedulingAPI.Models;

namespace UniversitySchedulingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OfferingsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public OfferingsController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Student-facing: list available offerings
        [HttpGet]
        public async Task<IActionResult> GetOfferings()
        {
            var offerings = await _db.ScheduledOfferings
                .Include(o => o.Course).ThenInclude(c => c.SubjectArea)
                .Include(o => o.Instructor)
                .Include(o => o.Meetings)
                .Include(o => o.Registrations)
                .ToListAsync();

            var result = offerings.Select(o => new
            {
                o.Id,
                Course = $"{o.Course.SubjectArea.Code} {o.Course.Number} - {o.Course.Title}",
                o.Section,
                Term = o.TermId,
                Instructor = $"{o.Instructor.FirstName} {o.Instructor.LastName}",
                Meetings = o.Meetings.Select(m => new { m.DayOfWeek, m.StartTime, m.EndTime, m.Location }),
                Capacity = o.Capacity,
                Enrolled = o.Registrations.Count(r => r.Status == "Enrolled"),
                o.Status,
                o.Modality
            });

            return Ok(result);
        }

        // Student-facing: details
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOffering(int id)
        {
            var o = await _db.ScheduledOfferings
                .Include(x => x.Course).ThenInclude(c => c.SubjectArea)
                .Include(x => x.Instructor)
                .Include(x => x.Meetings)
                .Include(x => x.Registrations).ThenInclude(r => r.Student)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (o == null) return NotFound();

            return Ok(new
            {
                o.Id,
                Course = new { o.Course.Id, Subject = o.Course.SubjectArea.Code, o.Course.Number, o.Course.Title, o.Course.Credits },
                Term = o.TermId,
                Instructor = new { o.Instructor.Id, Name = $"{o.Instructor.FirstName} {o.Instructor.LastName}", o.Instructor.Email },
                Meetings = o.Meetings.Select(m => new { m.DayOfWeek, m.StartTime, m.EndTime, m.Location }),
                Capacity = o.Capacity,
                Enrolled = o.Registrations.Count(r => r.Status == "Enrolled"),
                o.Status,
                o.Modality
            });
        }

        // Admin-facing: view offering with details
        [HttpGet("admin/{id}")]
        public async Task<IActionResult> GetOfferingAdmin(int id)
        {
            var o = await _db.ScheduledOfferings
                .Include(x => x.Course).ThenInclude(c => c.SubjectArea)
                .Include(x => x.Instructor)
                .Include(x => x.Meetings)
                .Include(x => x.Registrations).ThenInclude(r => r.Student)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (o == null) return NotFound();

            return Ok(new
            {
                o.Id,
                Course = new { o.Course.Id, Subject = o.Course.SubjectArea.Code, o.Course.Number, o.Course.Title, o.Course.Credits },
                Term = o.TermId,
                Instructor = new { o.Instructor.Id, Name = $"{o.Instructor.FirstName} {o.Instructor.LastName}", o.Instructor.Email },
                Meetings = o.Meetings.Select(m => new { m.DayOfWeek, m.StartTime, m.EndTime, m.Location }),
                Capacity = o.Capacity,
                Enrolled = o.Registrations.Count(r => r.Status == "Enrolled"),
                SeatsAvailable = o.Capacity - o.Registrations.Count(r => r.Status == "Enrolled"),
                Registrations = o.Registrations.Select(r => new { r.Id, Student = $"{r.Student.FirstName} {r.Student.LastName}", r.Status, r.CreatedAt })
            });
        }
    }
}