using LibraryManagementSystem.Models.Entities;

namespace LibraryManagementSystem.Models.DTO
{
    public class UpdateReservationdto
    {
        public int Id { get; set; }
        public DateTime ReservedOn { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; }
    }
}
