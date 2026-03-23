namespace UniversitySchedulingAPI.Models
{
    public class ScheduledOffering
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public int TermId { get; set; }
        public Term Term { get; set; } = null!;
        public string Section { get; set; } = "A";
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; } = null!;
        public int Capacity { get; set; }
        public string Status { get; set; } = "Open";
        public string? Modality { get; set; }

        public List<Meeting> Meetings { get; set; } = new();
        public List<Registration> Registrations { get; set; } = new();
    }
}