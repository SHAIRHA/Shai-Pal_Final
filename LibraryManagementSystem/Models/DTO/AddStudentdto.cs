namespace LibraryManagementSystem.Models.DTO
{
    public class AddStudentdto
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Course { get; internal set; }
        public int YearLevel { get; set; }
    }
        
}
