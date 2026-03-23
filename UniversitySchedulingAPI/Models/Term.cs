namespace UniversitySchedulingAPI.Models
{
    public class Term
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public DateOnly RegistrationOpen { get; set; }
        public DateOnly RegistrationClose { get; set; }
    }
}