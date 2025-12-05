using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.DTO;
using LibraryManagementSystem.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public UsersController(ApplicationDbContext context)
        {
            dbContext = context;
        }

        [HttpGet]
        public IActionResult GetAllUsers()
        {
            return Ok(dbContext.User.ToList());
        }

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetUserById(int id)
        {
            var user = dbContext.User.Find(id);
            if (user == null) return NotFound();

            return Ok(user);
        }

        [HttpPost]
        public IActionResult AddUser(AddUserdto addUserdto)
        {
            var user = new User()
            {
                Id = addUserdto.Id,
                Username = addUserdto.Username,
                Password = addUserdto.Password,
                Role = addUserdto.Role
            };


            dbContext.User.Add(user);
            dbContext.SaveChanges();

            var get_user = dbContext.User.Find(user.Id);

            return Ok(get_user);
        }

        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateUser(int id, UpdateUserdto updateUserdto)
        {
            var user = dbContext.User.Find(id);
            if (user == null) return NotFound();

            user.Id = updateUserdto.Id;
            user.Username = updateUserdto.Username;
            user.Password = updateUserdto.Password;
           

            dbContext.SaveChanges();
            return Ok(user);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteUser(int id)
        {
            var user = dbContext.User.Find(id);
            if (user == null) return NotFound();

            dbContext.User.Remove(user);
            dbContext.SaveChanges();
            return Ok();
        }
    }
}
