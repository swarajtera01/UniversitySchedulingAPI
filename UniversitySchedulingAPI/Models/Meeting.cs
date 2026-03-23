namespace UniversitySchedulingAPI.Models
{
    public class Meeting
    {
        public int Id { get; set; }
        public int ScheduledOfferingId { get; set; }
        public ScheduledOffering ScheduledOffering { get; set; } = null!;
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly StartTime { get; set; } = new TimeOnly(9, 0);
        public TimeOnly EndTime { get; set; } = new TimeOnly(10, 0);
        public string? Location { get; set; }

        /// <summary>
        /// Validates that the meeting times are logically valid (start before end).
        /// </summary>
        public bool IsValidTimeRange() => StartTime < EndTime;
    }
}
