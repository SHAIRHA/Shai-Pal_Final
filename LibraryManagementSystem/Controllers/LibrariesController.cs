using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.DTO;
using LibraryManagementSystem.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibrariesController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public LibrariesController(ApplicationDbContext DbContext)
        {
            dbContext = DbContext;
        }

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetAllLibraries()
        {
            return Ok(dbContext.Libraries.ToList());
        }


        [HttpGet]
        public IActionResult GetLibraryById(int id)
        {
            var library = dbContext.Libraries.Find(id);

            if (library is null)
            {
                return NotFound();
            }

            return Ok(library);
        }

        [HttpPost]
        public IActionResult AddLibrary(AddLibrarydto addLibraryDto)
        {
            var libraryEntity = new Library
            {
                Name = addLibraryDto.Name,
                Address = addLibraryDto.Address,
                ContactNumber = addLibraryDto.ContactNumber,
                Email = addLibraryDto.Email,
                OpeningHours = addLibraryDto.OpeningHours,
                TotalBooks = addLibraryDto.TotalBooks,
                IsActive = addLibraryDto.IsActive,
               
            };

            dbContext.Add(libraryEntity);
            dbContext.SaveChanges();

            var payload = new AddLibrarydto
            {
                Address = libraryEntity.Address,
                ContactNumber = libraryEntity.ContactNumber,
                Name= libraryEntity.Name,
                Email= libraryEntity.Email,
                OpeningHours = libraryEntity.OpeningHours,
                TotalBooks= libraryEntity.TotalBooks,
                IsActive= libraryEntity.IsActive,
            };

            return Ok(payload);

        }
        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateLibrary(int id, UpdateLibraryDto updateLibraryDto)
        {
            var library = dbContext.Libraries.Find(id);

            if (library is null)
            {
                return NotFound();
            }

            library.Name = updateLibraryDto.Name;
            library.Address = updateLibraryDto.Address;
            library.ContactNumber = updateLibraryDto.ContactNumber;
            library.Email = updateLibraryDto.Email;
            library.OpeningHours = updateLibraryDto.OpeningHours;
            library.TotalBooks = updateLibraryDto.TotalBooks;
            library.IsActive = updateLibraryDto.IsActive;


            dbContext.SaveChanges();

            return Ok(library);


        }
        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteLibrary(int id)
        {
            var Library = dbContext.Libraries.Find(id);

            if (Library is null)
            {
                return NotFound();
            }

            dbContext.Libraries.Remove(Library);
            dbContext.SaveChanges();

            return Ok();
        }

    }
}
