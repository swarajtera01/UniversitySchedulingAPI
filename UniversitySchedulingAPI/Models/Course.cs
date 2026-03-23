namespace UniversitySchedulingAPI.Models
{
    public class Course
    {
        public int Id { get; set; }
        public int SubjectAreaId { get; set; }
        public SubjectArea SubjectArea { get; set; } = null!;
        public string Number { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int Credits { get; set; }
        public bool IsActive { get; set; }
    }
}