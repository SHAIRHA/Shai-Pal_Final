using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.DTO;
using LibraryManagementSystem.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public LoanController(ApplicationDbContext context)
        {
            dbContext = context;
        }

        [HttpGet]
        public IActionResult GetAllLoans()
        {
            return Ok(dbContext.Loan.ToList());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetLoanById(int id)
        {
            var loan = dbContext.Loan.Find(id);
            if (loan == null)
            {
                return NotFound();
            }

            return Ok(loan);
        }

        [HttpPost]
        public IActionResult AddLoan(AddLoandto addLoandto)
        {
            var entity = new Loan
            {
                Id = addLoandto.Id,
                BookId = addLoandto.BookId,
                Book = addLoandto.Book,
                UserId = addLoandto.UserId,
                User = addLoandto.User,
                BorrowDate = addLoandto.BorrowDate,
                DueDate = addLoandto.DueDate,
                ReturnDate = addLoandto.ReturnDate,
                
            };

            dbContext.Loan.Add(entity);
             dbContext.SaveChanges();

            return Ok(entity);
        }

        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateLoan(int id, UpdateLoandto updateLoandto)
        {
            var loan = dbContext.Loan.Find(id);
            if (loan == null)
            {
                return NotFound();
            }

            loan.Id = updateLoandto.Id;
            loan.BookId = updateLoandto.BookId;
            loan.Book = updateLoandto.Book;
            loan.UserId = updateLoandto.UserId;
            loan.User = updateLoandto.User;
            loan.BorrowDate = updateLoandto.BorrowDate;
            loan.DueDate = updateLoandto.DueDate;
            loan.ReturnDate = updateLoandto.ReturnDate;
            

            dbContext.SaveChanges();
            return Ok(loan);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteLoan(int id)
        {
            var loan = dbContext.Loan.Find(id);
            if (loan == null)
            {
                return NotFound();
            }

            dbContext.Loan.Remove(loan);
            dbContext.SaveChanges();
            return Ok();
        }
    }
}
