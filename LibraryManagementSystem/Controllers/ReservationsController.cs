using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.DTO;
using LibraryManagementSystem.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public ReservationController(ApplicationDbContext context)
        {
            dbContext = context;
        }

        [HttpGet]
        public IActionResult GetAllReservations()
        {
            return Ok(dbContext.Reservations.ToList());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetReservationById(int id)
        {
            var reservation = dbContext.Reservations.Find(id);
            if (reservation == null)
            {
                return NotFound();
            }

            return Ok(reservation);
        }

        [HttpPost]
        public IActionResult AddReservation(AddReservationdto addReservationdto)
        {
            var entity = new Reservation
            {
                Id = addReservationdto.Id,
                ReservedOn = addReservationdto.ReservedOn,
                BookId = addReservationdto.BookId,
                Book = addReservationdto.Book
            };

            dbContext.Reservations.Add(entity);
            dbContext.SaveChanges();

            return Ok(entity);
        }

        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateReservation(int id, UpdateReservationdto updateReservationdto)
        {
            var reservation = dbContext.Reservations.Find(id);
            if (reservation == null)
            {
                return NotFound();

            }

            reservation.Id = updateReservationdto.Id;
            reservation.ReservedOn = updateReservationdto.ReservedOn;
            reservation.BookId = updateReservationdto.BookId;
            reservation.Book = updateReservationdto.Book;

            dbContext.SaveChanges();
            return Ok(reservation);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteReservation(int id)
        {
            var reservation = dbContext.Reservations.Find(id);
            if (reservation == null)
            {
                return NotFound();
            }

            dbContext.Reservations.Remove(reservation);
            dbContext.SaveChanges();
            return Ok();
        }
    }
}
