using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly StudentDBContext _studentDbContext;

        public StudentController(StudentDBContext studentDbContext)
        {
            _studentDbContext = studentDbContext;
        }

        // GET: api/Student/GetStudent
        [HttpGet("GetStudent")]
        public async Task<IEnumerable<Student>> GetStudents()
        {
            return await _studentDbContext.Students.ToListAsync();
        }

        // POST: api/Student/AddStudent
        [HttpPost("AddStudent")]
        public async Task<ActionResult<Student>> AddStudent(Student objStudent)
        {
            _studentDbContext.Students.Add(objStudent);
            await _studentDbContext.SaveChangesAsync();

            return Ok(objStudent);
        }

        // update API Call
        // user enters the student id => we will find the record and we'll update the fields.

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, Student student)
        {

          var existingStudent =   await _studentDbContext.Students.FindAsync(id);

            if (existingStudent == null)
            {
                return NotFound();
            }
            existingStudent.Name = student.Name;

            existingStudent.Course = student.Course;

            await _studentDbContext.SaveChangesAsync();

            return Ok(existingStudent);


        }
    }

}