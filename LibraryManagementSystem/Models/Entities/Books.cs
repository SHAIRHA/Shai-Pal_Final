using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models.Entities
{
    public class Books
    {
        [Key]
        public int BookId { get; set; }
        private string _title = default!;
        public Guid Id { get; set; }
        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Title cannot be empty.");
                _title = value.Trim();
            }
        }

        public string Author { get; set; } = "";
        public string Isbn { get; set; } = "";
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        
    }
}
