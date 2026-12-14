using BookLoanAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BookLoanAPI.Data
{
    public class BookLoanContext : DbContext
    {
        public BookLoanContext(DbContextOptions<BookLoanContext> options)
            : base(options)
        {
        }

        public DbSet<Author> Author { get; set; }
        public DbSet<Book> Book {  get; set; }
        public DbSet<BookAuthor> BookAuthor { get; set; }
        public DbSet<Copy> Copy { get; set; }
        public DbSet<Loan> Loan { get; set; }
        public DbSet<Member> Member { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<BookAuthor>()
                .HasKey(ba => new { ba.BookId, ba.AuthorId });

            modelBuilder.Entity<Book>()
                .HasIndex(b => b.Isbn)
                .IsUnique();

            modelBuilder.Entity<Copy>()
                .HasIndex(c => c.Barcode)
                .IsUnique();

            modelBuilder.Entity<Member>()
                .HasIndex(m => m.Email)
                .IsUnique();

            modelBuilder.Entity<Book>()
                .Property(b => b.Rating)
                .HasPrecision(3, 1);
        }

    }
}
