using Building_from_scratch.Models;
using Microsoft.EntityFrameworkCore;

namespace Building_from_scratch.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Registration> Registrations { get; set; }
        public DbSet <StudentDetail> StudentDetails { get; set; }

    }
}
