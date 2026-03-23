namespace UniversitySchedulingAPI.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        public string EmployeeNumber { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}