using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models.Entities
{
    public class Fine
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = default!;
        public decimal Amount { get; set; }
        public string Reason { get; set; } = "";
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
    }
}
