namespace Building_from_scratch.Models
{
    public class RegistrationDto
    {
        public required string CourseId { get; set; }

        public required string StudentDetailId { get; set; }
    }
    public class CreateRegistrationDto
    {
        public required string CourseId { get; set; }

        public required string StudentDetailId { get; set; }
    }
}
