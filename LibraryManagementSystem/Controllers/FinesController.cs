using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.DTO;
using LibraryManagementSystem.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FinesController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public FinesController(ApplicationDbContext context)
        {
            dbContext = context;
        }

        [HttpGet]
        public IActionResult GetAllFines()
        {
            return Ok(dbContext.Fine.ToList());
        }

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetFineById(int id)
        {
            var fine = dbContext.Fine.Find(id);
            if (fine == null) return NotFound();

            return Ok(fine);
        }

        [HttpPost]
        public IActionResult AddFine(AddFinedto addFinedto)
        {
            var entity = new Fine
            {
                Id = addFinedto.Id,
                UserId = addFinedto.UserId,
                User = addFinedto.User,
                Amount = addFinedto.Amount,
                Reason = addFinedto.Reason,
                IssuedAt = addFinedto.IssuedAt
            };

            dbContext.Fine.Add(entity);
            dbContext.SaveChanges();

            return Ok(entity);
        }

        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateFine(int id, UpdateFinedto updateFinedto)
        {
            var fine = dbContext.Fine.Find(id);
            if (fine == null) return NotFound();

            fine.Amount = updateFinedto.Amount;
            fine.Reason = updateFinedto.Reason;
            fine.IssuedAt = updateFinedto.IssuedAt;

            dbContext.SaveChanges();
            return Ok(fine);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteFine(int id)
        {
            var fine = dbContext.Fine.Find(id);
            if (fine == null) return NotFound();

            dbContext.Fine.Remove(fine);
            dbContext.SaveChanges();
            return Ok();
        }
    }
}
