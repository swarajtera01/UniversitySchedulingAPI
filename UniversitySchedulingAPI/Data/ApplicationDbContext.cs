using Microsoft.EntityFrameworkCore;
using UniversitySchedulingAPI.Models;

namespace UniversitySchedulingAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<SubjectArea> SubjectAreas { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Term> Terms { get; set; } = null!;
        public DbSet<Instructor> Instructors { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<ScheduledOffering> ScheduledOfferings { get; set; } = null!;
        public DbSet<Meeting> Meetings { get; set; } = null!;
        public DbSet<Registration> Registrations { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SubjectArea>().HasIndex(s => s.Code).IsUnique();
            modelBuilder.Entity<Course>().HasIndex(c => new { c.SubjectAreaId, c.Number }).IsUnique();

            modelBuilder.Entity<Meeting>()
                .HasOne(m => m.ScheduledOffering)
                .WithMany(s => s.Meetings)
                .HasForeignKey(m => m.ScheduledOfferingId);

            modelBuilder.Entity<Registration>().HasIndex(r => new { r.StudentId, r.ScheduledOfferingId }).IsUnique();
            modelBuilder.Entity<Registration>().Property(r => r.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        }

        public override int SaveChanges()
        {
            ValidateRegistrations();
            ValidateMeetingTimes();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ValidateRegistrations();
            ValidateMeetingTimes();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ValidateRegistrations()
        {
            var registrations = ChangeTracker.Entries<Registration>()
                .Where(e => e.State == EntityState.Added)
                .Select(e => e.Entity)
                .ToList();

            foreach (var registration in registrations)
            {
                // Check for duplicate enrollment (same student, same offering, currently enrolled)
                // Note: Only check ENROLLED status - student can re-register after dropping
                var isDuplicate = Registrations.Any(r => 
                    r.StudentId == registration.StudentId && 
                    r.ScheduledOfferingId == registration.ScheduledOfferingId &&
                    r.Status == "Enrolled");

                if (isDuplicate)
                {
                    throw new DbUpdateException(
                        $"Student {registration.StudentId} is already registered for offering {registration.ScheduledOfferingId}.",
                        new InvalidOperationException());
                }

                // Check capacity constraint - only for "Enrolled" status
                if (registration.Status == "Enrolled")
                {
                    // Get all registrations being added in this batch
                    var newRegistrationsForOffering = registrations
                        .Where(r => r.ScheduledOfferingId == registration.ScheduledOfferingId && r.Status == "Enrolled")
                        .Count();

                    // Get the offering - try to find it in the change tracker first
                    var offeringEntry = ChangeTracker.Entries<ScheduledOffering>()
                        .FirstOrDefault(e => e.Entity.Id == registration.ScheduledOfferingId);

                    ScheduledOffering offering;
                    if (offeringEntry != null)
                    {
                        offering = offeringEntry.Entity;
                    }
                    else
                    {
                        offering = ScheduledOfferings.FirstOrDefault(o => o.Id == registration.ScheduledOfferingId);
                    }

                    if (offering != null)
                    {
                        // Count existing enrolled registrations in the database (not including new ones being added)
                        var existingEnrolledCount = Registrations
                            .Local
                            .Where(r => r.ScheduledOfferingId == registration.ScheduledOfferingId && r.Status == "Enrolled")
                            .Count(r => ChangeTracker.Entries<Registration>()
                                .FirstOrDefault(e => e.Entity == r)?.State != EntityState.Added);

                        var totalEnrolled = existingEnrolledCount + newRegistrationsForOffering;

                        if (totalEnrolled > offering.Capacity)
                        {
                            throw new InvalidOperationException(
                                $"Cannot register for offering {registration.ScheduledOfferingId}: capacity ({offering.Capacity}) has been reached.");
                        }
                    }
                }
            }
        }

        private void ValidateMeetingTimes()
        {
            var meetings = ChangeTracker.Entries<Meeting>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified)
                .Select(e => e.Entity);

            foreach (var meeting in meetings)
            {
                if (!meeting.IsValidTimeRange())
                {
                    throw new InvalidOperationException(
                        $"Meeting time range is invalid: start time ({meeting.StartTime}) must be before end time ({meeting.EndTime}).");
                }
            }
        }
    }
}