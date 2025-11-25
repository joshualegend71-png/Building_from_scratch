using Building_from_scratch.Data;
using Building_from_scratch.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Building_from_scratch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public RegistrationController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        [HttpPost]
        public async Task<IActionResult> Register(CreateRegistrationDto input)
        {
            var student = await dbContext.StudentDetails.FindAsync(input.StudentDetailId);
            if (student is null)
            {
                return BadRequest(new { message = "Student not found" });
            }
            var course = await dbContext.Courses.FindAsync(input.CourseId);
            if (course is null)
            {
                return BadRequest(new { message = "Course not found" });
            }
            var exist = await dbContext.Registrations.AnyAsync(e => e.StudentDetailId == input.StudentDetailId && e.CourseId == input.CourseId);
            if (exist)
            {
                return BadRequest(new { message = "Student already enrolled in this course" });
            }
            var registration = new Registration
            {
                StudentDetailId = input.StudentDetailId,
                CourseId = input.CourseId,
            };
            dbContext.Registrations.Add(registration);
            await dbContext.SaveChangesAsync();
            return Ok(registration);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var get = await dbContext.Registrations.FindAsync(id);
            if (get is null)
            {
                return NotFound();
            }
            var getregistration = new RegistrationDto
            {
                StudentDetailId = get.StudentDetailId,
                CourseId = get.CourseId,
            };
            return Ok(getregistration);



        }
    }
}
