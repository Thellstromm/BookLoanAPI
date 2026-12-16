using System.ComponentModel.DataAnnotations;

namespace BookLoanAPI.Dtos
{
    public class CreateBookDto
    {
        [Required] 
        public string Title { get; set; } = string.Empty;
        [Required] 
        public string Isbn { get; set; } = string.Empty;
        public decimal? Rating { get; set; }
        public int ReleaseYear { get; set; }
        public List<int> AuthorId { get; set; } = new();
    }
}
