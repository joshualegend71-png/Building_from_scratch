namespace Building_from_scratch.Models
{
    public class StudentDetailDto
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }

        public required string LastName { get; set; }

        public required string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
    }
    public class CreateStudentDetailDto()
    {
        public required string FirstName { get; set; }

        public required string LastName { get; set; }

        public required string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
    }
    public class UpdatedStudentDetailDto()
    {
        public required string FirstName { get; set; }

        public required string LastName { get; set; }

        public required string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
    }
}
