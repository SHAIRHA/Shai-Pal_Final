using LibraryManagementSystem.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models.DTO
{
    public abstract class UpdateUserdto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
       
    }
}
