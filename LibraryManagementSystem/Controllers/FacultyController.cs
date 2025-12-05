using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.DTO;
using LibraryManagementSystem.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacultyController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public FacultyController(ApplicationDbContext context)
        {
            dbContext = context;
        }

        [HttpGet]
        public IActionResult GetAllFaculty()
        {
            var getFaculties = dbContext.Faculty.ToList();
            return Ok(getFaculties);
        }


        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetFacultyById(int id)
        {
            var faculty = dbContext.Faculty.Find(id);
            if (faculty == null)
            {
                return NotFound();
            }

            return Ok(faculty);
        }


        [HttpPost]
        public IActionResult AddFaculty(AddFacultydto addFacultydto)
        {
            var entity = new Faculty
            {
                Id = addFacultydto.Id,
                Name = addFacultydto.Name,
                Department = addFacultydto.Department,
                Email = addFacultydto.Email
            };

            dbContext.Faculty.Add(entity);
             dbContext.SaveChanges();

            var getFaculty = dbContext.Faculty.Find(entity.Id);

            return Ok(getFaculty);
        }

        [HttpPost("Lol/")]
        public IActionResult AddFacultyA(AddFacultydto addFacultydto)
        {
            var entity = new Faculty
            {
                Id = addFacultydto.Id,
                Name = addFacultydto.Name,
                Department = addFacultydto.Department,
                Email = addFacultydto.Email
            };

            dbContext.Faculty.Add(entity);
            dbContext.SaveChanges();

            var getFaculty = dbContext.Faculty.Find(entity.Id);

            return Ok(getFaculty);
        }

        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateFaculty(int id, UpdateFacultydto updateFacultydto)
        {
            var faculty = dbContext.Faculty.Find(id);
            if (faculty == null)
            {
                return NotFound();
            }

            faculty.Id = updateFacultydto.Id;
            faculty.Name = updateFacultydto.Name;
            faculty.Department = updateFacultydto.Department;
            faculty.Email = updateFacultydto.Email;

            dbContext.SaveChanges();
            return Ok(faculty);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteFaculty(int id)
        {
            var faculty = dbContext.Faculty.Find(id);
            if (faculty == null) return NotFound();

            dbContext.Faculty.Remove(faculty);
            dbContext.SaveChanges();
            return Ok();
        }
    }
}
