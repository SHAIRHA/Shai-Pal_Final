namespace LibraryManagementSystem.Models.DTO
{
    public class UpdateFacultydto
    {
        public int Id { get; set; }
        public string Name { get; internal set; }
        public string Department { get; internal set; }
        public string Email { get; internal set; }
    }
}
