using System.ComponentModel.DataAnnotations;

namespace Building_from_scratch.Models
{
    public class Registration
    {
        public int Id { get; set; }

        public required string CourseId { get; set; }
  
        public Course Course { get; set; }

        public required string StudentDetailId { get; set; }
        public StudentDetail StudentDetail { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

    }
}
