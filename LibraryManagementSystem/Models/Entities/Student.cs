using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models.Entities
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        public string Name { get; set; }

        public string Email { get; set; }
        public string Course { get; set; }
        public int YearLevel { get; set; }

       
    }
}
