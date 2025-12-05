using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.DTO;
using LibraryManagementSystem.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public BookController(ApplicationDbContext DbContext)
        {
            dbContext = DbContext;
        }

        
        [HttpGet]
        public IActionResult GetAllBook()
        {
            return Ok(dbContext.Book.ToList());
        }

        
        [HttpGet("{id:int}")]
        public IActionResult GetBookById(int id)
        {
            var Book = dbContext.Book.Find(id);

            if (Book is null)
            {
                return NotFound();
            }

            return Ok(Book);
        }

        
        [HttpPost]
        public IActionResult AddBook(AddBookdto addBookdto) 
        {
            var bookEntity = new Book
            {
                Book_Id = addBookdto.Book_Id,
                Id = addBookdto.Id,
                Title = addBookdto.Title,
                Author = addBookdto.Author,
                Isbn = addBookdto.Isbn,
                TotalCopies = addBookdto.TotalCopies,
                AvailableCopies = addBookdto.AvailableCopies,

            };

            dbContext.Book.Add(bookEntity);
            dbContext.SaveChanges();

            return Ok(bookEntity);
        }

        
        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateBook(int id, UpdateBookdto updateBookdto)
        {
            var book = dbContext.Book.Find(id);

            if (book is null)
            {
                return NotFound();
            }

            book.Book_Id = updateBookdto.Book_Id;
            book.Id = updateBookdto.Id;
            book.Title = updateBookdto.Title;
            book.Book_Id = updateBookdto.Book_Id;
            book.Author = updateBookdto.Author;
            book.Isbn = updateBookdto.Isbn;
            book.TotalCopies = updateBookdto.TotalCopies;
            book.AvailableCopies = updateBookdto.AvailableCopies;


            dbContext.SaveChanges();

            return Ok(book);
        }

        
        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteBook(int id)
        {
            var book = dbContext.Book.Find(id);

            if (book is null)
            {
                return NotFound();
            }

            dbContext.Book.Remove(book);
            dbContext.SaveChanges();

            return Ok();
        }
    }
}
