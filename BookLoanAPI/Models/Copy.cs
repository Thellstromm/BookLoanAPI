using System.ComponentModel.DataAnnotations;

namespace BookLoanAPI.Models
{
    public class Copy
    {
        public int CopyId { get; set; }
        [MaxLength(50)]
        public string Barcode { get; set; } = null!;
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public ICollection<Loan> Loans { get; set; } = new List<Loan>();

    }
}
