using System.ComponentModel.DataAnnotations;

namespace BookLoanAPI.Models
{
    public class Author
    {
        public int AuthorId { get; set; }

        [MaxLength(50)] 
        public string Name { get; set; } = null!;
        public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    }
}
