using LibraryManagementSystem.Models.Entities;
using System.ComponentModel.DataAnnotations;

public class Reservation
{
    [Key]
    public int Id { get; set; }
    public DateTime ReservedOn { get; set; }
    public int BookId { get; set; }
    public Book Book { get; set; }
}
