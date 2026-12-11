
using Microsoft.AspNetCore.Mvc;
using StudentDirectoryAPI_Ass.Models;

namespace StudentDirectoryAPI_Ass.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Arun", Department = "CSE" },
            new Student { Id = 2, Name = "Priya", Department = "ECE" },
            new Student { Id = 3, Name = "Karthik", Department = "IT" },
            new Student { Id = 4, Name = "naveen", Department = "cse" }

        };

        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(students);
        }


        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            return Ok(student);
        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            var existingStudent = students.FirstOrDefault(s => s.Id == student.Id);

            if (existingStudent != null)
            {
                return Conflict("Student ID already exists");
            }

            students.Add(student);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                student
            );
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            students.Remove(student);

            return Ok("Student deleted successfully");
        }
    }
}
