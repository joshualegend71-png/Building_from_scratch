using System.ComponentModel.DataAnnotations;

namespace Building_from_scratch.Models
{
    public class Course
    {
        public int Id { get; set; }


        [MaxLength(50)]
        public required string CourseCode { get; set; }

        public required string CourseTitle { get; set; }

        public required int CourseUnit { get; set; }

        public List<Registration> Registrations { get; set; } = new List<Registration>();

    }
}
