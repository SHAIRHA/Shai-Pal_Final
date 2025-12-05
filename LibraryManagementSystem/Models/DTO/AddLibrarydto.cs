namespace LibraryManagementSystem.Models.DTO
{
    public class AddLibrarydto
    {
        public int Id { get; set; }                
        public string Name { get; set; }           
        public string Address { get; set; }        
        public string ContactNumber { get; set; }  
        public string Email { get; set; }         
        public string OpeningHours { get; set; }   
        public int TotalBooks { get; set; }        
        public bool IsActive { get; set; }
    }


}
