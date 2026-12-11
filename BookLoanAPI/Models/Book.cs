using System.ComponentModel.DataAnnotations;

namespace BookLoanAPI.Models
{
    public class Book
    {
        public int BookId { get; set; }
        [MaxLength(50)] 
        public string Title { get; set; } = null!;
        [MaxLength(50)] 
        public string ISBN { get; set; } = null!;
        public decimal? Rating { get; set; }
        public int ReleaseYear { get; set; }
        public ICollection<Copy> Copies { get; set; } = new List<Copy>();
        public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    }
}
