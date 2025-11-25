using Building_from_scratch.Data;
using Building_from_scratch.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Building_from_scratch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentDetailController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public StudentDetailController(ApplicationDbContext dbContext)
        { 
            this.dbContext = dbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllStudentDetail()
        {
            var students = await dbContext.StudentDetails.Select(s => new StudentDetailDto
            {
                Id = s.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth,
            }).ToListAsync();

            return Ok(students);
        }
        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetAllStudentDetailId(int id)
        {
            var studentId = await dbContext.StudentDetails.FindAsync(id);
            if(studentId == null)
            {
                return NotFound();
            }
            var studentDto = new StudentDetailDto
            {
                Id = studentId.Id,
                FirstName = studentId.FirstName,
                LastName = studentId.LastName,
                Email = studentId.Email,
                DateOfBirth = studentId.DateOfBirth,
            };
            return Ok(studentDto);
        }
        [HttpPost]
        public async Task<IActionResult> CreateStudentDetail(CreateStudentDetailDto input)
        {
            var studentDetail = new StudentDetail
            {
                FirstName = input.FirstName,
                LastName = input.LastName,
                Email = input.Email,
                DateOfBirth = input.DateOfBirth,
            };
            dbContext.StudentDetails.Add(studentDetail);
            await dbContext.SaveChangesAsync();
            return Ok(studentDetail);
        }
        [HttpPut]
        [Route("{id:int}")]
        public async Task<IActionResult> UpdateStudentDetail(int id, UpdatedStudentDetailDto update)
        {
            var student = await dbContext.StudentDetails.FindAsync(id);
            if(student is null)
            {
                return NotFound();
            }

                student.FirstName = update.FirstName;
                student.LastName = update.LastName;
                student.Email = update.Email;
                student.DateOfBirth = update.DateOfBirth; 
            await dbContext.SaveChangesAsync();
            return Ok(student);
        }
        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> DeleteStudentDetail(int id)
        {
            var student = await dbContext.StudentDetails.FindAsync(id);
            if (student is null)
            {
                return NotFound(); 
            }
            dbContext.StudentDetails.Remove(student);
            dbContext.SaveChanges();
            return Ok();
        }
    }
}
