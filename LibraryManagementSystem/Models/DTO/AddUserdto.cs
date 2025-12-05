using LibraryManagementSystem.Models.Entities;

namespace LibraryManagementSystem.Models.DTO
{
    public abstract class AddUserdto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }   
    }
}
