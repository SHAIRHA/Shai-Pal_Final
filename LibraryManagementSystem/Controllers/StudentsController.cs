using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.DTO;
using LibraryManagementSystem.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public StudentController(ApplicationDbContext context)
        {
            dbContext = context;
        }

        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(dbContext.Student.ToList());
        }

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetStudentById(int id)
        {
            var student = dbContext.Student.Find(id);
            if (student == null)
            {
                return NotFound();

            }
            return Ok(student);
        }

        [HttpPost]
        public IActionResult AddStudent(AddStudentdto addStudentdto)
        {
            var entity = new Student
            {
                StudentId = addStudentdto.StudentId,
                Name = addStudentdto.Name,
                Email = addStudentdto.Email,
                Course = addStudentdto.Course,
                YearLevel = addStudentdto.YearLevel
            };

            dbContext.Student.Add(entity);
            dbContext.SaveChanges();

            return Ok(entity);
        }

        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateStudent(int id, UpdateStudentdto updateStudentdto)
        {
            var student = dbContext.Student.Find(id);
            if (student == null)
            {
                return NotFound();
            }

            student.StudentId = updateStudentdto.StudentId;
            student.Name = updateStudentdto.Name;
            student.Email = updateStudentdto.Email;
            student.Course = updateStudentdto.Course;
            student.YearLevel = updateStudentdto.YearLevel;

            dbContext.SaveChanges();
            return Ok(student);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = dbContext.Student.Find(id);
            if (student == null)
            {
                return NotFound();
            }

            dbContext.Student.Remove(student);
            dbContext.SaveChanges();
            return Ok();
        }
    }
}
