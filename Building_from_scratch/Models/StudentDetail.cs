using System.ComponentModel.DataAnnotations;

namespace Building_from_scratch.Models
{
    public class StudentDetail
    {
        public int Id { get; set; }

        
        [MaxLength(50)]
        public required string FirstName { get; set; }

        public required string LastName { get; set; }

        public required string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<Registration> Registrations { get; set; } = new List<Registration>();



    }
}
