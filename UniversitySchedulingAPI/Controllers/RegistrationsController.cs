using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversitySchedulingAPI.Data;
using UniversitySchedulingAPI.Models;

namespace UniversitySchedulingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public RegistrationsController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Student context endpoints assume studentId provided in query or body for simplicity

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var student = await _db.Students.FindAsync(req.StudentId);
            if (student == null) return NotFound(new ProblemDetails { Title = "Student not found", Status = StatusCodes.Status404NotFound });

            var offering = await _db.ScheduledOfferings.Include(o => o.Term).Include(o => o.Registrations).FirstOrDefaultAsync(o => o.Id == req.ScheduledOfferingId);
            if (offering == null) return NotFound(new ProblemDetails { Title = "Offering not found", Status = StatusCodes.Status404NotFound });

            // business rules
            if (!string.Equals(offering.Status, "Open", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new ProblemDetails { Title = "Registration closed for offering", Detail = "Registration is not open for this offering", Status = StatusCodes.Status400BadRequest });

            var today = DateOnly.FromDateTime(DateTime.Today);
            if (today < offering.Term.RegistrationOpen || today > offering.Term.RegistrationClose)
                return BadRequest(new ProblemDetails { Title = "Registration closed for term", Detail = "Registration is not open for the term", Status = StatusCodes.Status400BadRequest });

            var enrolledCount = offering.Registrations.Count(r => r.Status == "Enrolled");
            if (enrolledCount >= offering.Capacity)
                return Conflict(new ProblemDetails { Title = "Capacity reached", Detail = "No seats are available for this offering", Status = StatusCodes.Status409Conflict });

            var existingReg = await _db.Registrations.FirstOrDefaultAsync(r => r.StudentId == req.StudentId && r.ScheduledOfferingId == req.ScheduledOfferingId);
            if (existingReg != null)
            {
                if (string.Equals(existingReg.Status, "Enrolled", StringComparison.OrdinalIgnoreCase))
                    return Conflict(new ProblemDetails { Title = "Duplicate registration", Detail = "Student already registered for this offering", Status = StatusCodes.Status409Conflict });

                // Re-enroll if previously dropped
                existingReg.Status = "Enrolled";
                existingReg.CreatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                return Ok(new { existingReg.Id });
            }

            var reg = new Registration { StudentId = req.StudentId, ScheduledOfferingId = req.ScheduledOfferingId, Status = "Enrolled", CreatedAt = DateTime.UtcNow };
            _db.Registrations.Add(reg);
            await _db.SaveChangesAsync();

            return Ok(new { reg.Id });
        }

        [HttpPost("drop")]
        public async Task<IActionResult> Drop([FromBody] DropRequest req)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var reg = await _db.Registrations.Include(r => r.Student).FirstOrDefaultAsync(r => r.Id == req.RegistrationId && r.StudentId == req.StudentId);
            if (reg == null) return NotFound(new ProblemDetails { Title = "Registration not found", Status = StatusCodes.Status404NotFound });

            if (string.Equals(reg.Status, "Dropped", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new ProblemDetails { Title = "Already dropped", Detail = "Registration has already been dropped", Status = StatusCodes.Status400BadRequest });

            reg.Status = "Dropped";
            await _db.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("student/{studentId}/schedule")]
        public async Task<IActionResult> GetSchedule(int studentId)
        {
            var regs = await _db.Registrations
                .Where(r => r.StudentId == studentId && r.Status == "Enrolled")
                .Include(r => r.ScheduledOffering).ThenInclude(o => o.Course).ThenInclude(c => c.SubjectArea)
                .Include(r => r.ScheduledOffering).ThenInclude(o => o.Instructor)
                .Include(r => r.ScheduledOffering).ThenInclude(o => o.Meetings)
                .ToListAsync();

            var result = regs.Select(r => new
            {
                r.Id,
                OfferingId = r.ScheduledOfferingId,
                Course = $"{r.ScheduledOffering.Course.SubjectArea.Code} {r.ScheduledOffering.Course.Number} - {r.ScheduledOffering.Course.Title}",
                r.ScheduledOffering.Section,
                r.ScheduledOffering.TermId,
                Instructor = $"{r.ScheduledOffering.Instructor.FirstName} {r.ScheduledOffering.Instructor.LastName}",
                Meetings = r.ScheduledOffering.Meetings.Select(m => new { m.DayOfWeek, m.StartTime, m.EndTime, m.Location })
            });

            return Ok(result);
        }

        [HttpGet("student/{studentId}/registrations")]
        public async Task<IActionResult> GetRegistrations(int studentId)
        {
            var regs = await _db.Registrations
                .Where(r => r.StudentId == studentId)
                .Include(r => r.ScheduledOffering).ThenInclude(o => o.Course).ThenInclude(c => c.SubjectArea)
                .Include(r => r.ScheduledOffering).ThenInclude(o => o.Instructor)
                .ToListAsync();

            var result = regs.Select(r => new { r.Id, r.Status, Course = $"{r.ScheduledOffering.Course.SubjectArea.Code} {r.ScheduledOffering.Course.Number} - {r.ScheduledOffering.Course.Title}", r.ScheduledOffering.Section, TermId = r.ScheduledOffering.TermId, Instructor = $"{r.ScheduledOffering.Instructor.FirstName} {r.ScheduledOffering.Instructor.LastName}", r.CreatedAt });

            return Ok(result);
        }
    }

    public class RegisterRequest
    {
        [System.ComponentModel.DataAnnotations.Required]
        public int StudentId { get; set; }
        [System.ComponentModel.DataAnnotations.Required]
        public int ScheduledOfferingId { get; set; }
    }

    public class DropRequest
    {
        [System.ComponentModel.DataAnnotations.Required]
        public int StudentId { get; set; }
        [System.ComponentModel.DataAnnotations.Required]
        public int RegistrationId { get; set; }
    }
}