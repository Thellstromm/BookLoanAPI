using Microsoft.EntityFrameworkCore.Metadata;
using System.ComponentModel.DataAnnotations;

namespace BookLoanAPI.Models
{
    public class Member
    {
        public int MemberId {  get; set; }

        [MaxLength(50)] 
        public string FirstName { get; set; } = null!;
        [MaxLength(50)] 
        public string LastName { get; set; } = null!;
        [MaxLength(50)] 
        public string Email { get; set; } = null!;
        public ICollection<Loan> Loans {  get; set; } = new List<Loan>();
    }
}
