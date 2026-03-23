namespace UniversitySchedulingAPI.Models
{
    public class Registration
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public int ScheduledOfferingId { get; set; }
        public ScheduledOffering ScheduledOffering { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = "Enrolled"; // or Dropped
    }
}