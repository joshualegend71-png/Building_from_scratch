using Building_from_scratch.Data;
using Building_from_scratch.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace Building_from_scratch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public CourseController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCourses()
        {
            var courses = await dbContext.Courses.Select(s => new CourseDto
            {
                Id = s.Id,
                CourseCode = s.CourseCode,
                CourseTitle = s.CourseTitle,
                CourseUnit = s.CourseUnit
            }).ToListAsync();

            return Ok(courses);
        }
        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetCourseById(int id)
        {
            var c = await dbContext.Courses.FindAsync(id);
            if (c is null)
            {
                return NotFound();
            }
            var coursedto = new CourseDto
            {
                Id = c.Id,
                CourseCode = c.CourseCode,
                CourseTitle = c.CourseTitle,
                CourseUnit = c.CourseUnit
            };
            return Ok(coursedto);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCourseDto input)
        {
            var courses = new Course
            {
                CourseCode = input.CourseCode,
                CourseTitle = input.CourseTitle,
                CourseUnit = input.CourseUnit
            };
            dbContext.Courses.Add(courses);
            await dbContext.SaveChangesAsync();
            return Ok(courses);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateCourseDto updated)
        {
            var mycourse = await dbContext.Courses.FindAsync(id);
            if (mycourse is null)
            {
                return NotFound();
            }
            mycourse.CourseCode = updated.CourseCode;
            mycourse.CourseTitle = updated.CourseTitle;
            mycourse.CourseUnit = updated.CourseUnit;
            await dbContext.SaveChangesAsync();
            return Ok(mycourse);
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var newcourse = await dbContext.Courses.FindAsync(id);
            if(newcourse is null)
            {
                return NotFound();
            }
            dbContext.Courses.Remove(newcourse);
            await dbContext.SaveChangesAsync();
            return Ok();
        }

    }
}
