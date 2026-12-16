
namespace BookLoanAPI.Dtos
{
    public class BookDto
    {
        public int BookId { get; set; }
        public string Title { get; set; } = null!;
        public string Isbn { get; set; } = null!;
        public decimal? Rating { get; set; }
        public int ReleaseYear { get; set; }
        public List<String> Authors { get; set; } = new();
    }
}
