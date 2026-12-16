using BookLoanAPI.Data;
using BookLoanAPI.Dtos;
using BookLoanAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace BookLoanAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly BookLoanContext _db;

        public BookController(BookLoanContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<BookDto>>> GetAll()
        {
            var books = await _db.Book
                .Select(b => new BookDto
                {
                    BookId = b.BookId,
                    Title = b.Title,
                    Isbn = b.Isbn,
                    Rating = b.Rating,
                    ReleaseYear = b.ReleaseYear,
                    Authors = b.BookAuthors.Select(ba => ba.Author.Name).ToList()
                })
                .ToListAsync();

            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> GetById(int id)
        {
            var book = await _db.Book
                .Where(b => b.BookId == id)
                .Select(b => new BookDto
                {
                    BookId = b.BookId,
                    Title = b.Title,
                    Isbn = b.Isbn,
                    Rating = b.Rating,
                    ReleaseYear = b.ReleaseYear,
                    Authors = b.BookAuthors.Select(ba => ba.Author.Name).ToList()
                })
                .FirstOrDefaultAsync();

            if (book == null)
            {
                return NotFound();
            }

            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<BookDto>> PostBook(CreateBookDto dto)
        {
            if (await _db.Book.AnyAsync(b => b.Isbn == dto.Isbn))
            {
                return Conflict("A book with this ISBN already exists.");
            }

            var authors = await _db.Author
                .Where(a => dto.AuthorId.Contains(a.AuthorId))
                .ToListAsync();

            if (authors.Count != dto.AuthorId.Distinct().Count())
            {
                return BadRequest("One or more authors do not exist.");
            }

            var book = new Book
            {
                Title = dto.Title,
                Isbn = dto.Isbn,
                Rating = dto.Rating,
                ReleaseYear = dto.ReleaseYear,
                BookAuthors = authors
                    .Select(a => new BookAuthor { AuthorId = a.AuthorId })
                    .ToList()
            };

            _db.Book.Add(book);
            await _db.SaveChangesAsync();

            var result = new BookDto
            {
                BookId = book.BookId,
                Title = book.Title,
                Isbn = book.Isbn,
                Rating = book.Rating,
                ReleaseYear = book.ReleaseYear,
                Authors = authors.Select(a => a.Name).ToList()
            };

            return CreatedAtAction(nameof(GetById), new { id = book.BookId }, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _db.Book.FindAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            _db.Book.Remove(book);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(int id, UpdateBook dto)
        {
            var book = await _db.Book
                .Include(b => b.BookAuthors)
                .FirstOrDefaultAsync(b => b.BookId == id);

            if (book == null)
            {
                return NotFound();
            }

            if (await _db.Book.AnyAsync(b => b.Isbn == dto.Isbn && b.BookId != id))
            {
                return Conflict("A book with this ISBN already exists.");
            }

            var authorIds = dto.AuthorId.Distinct().ToList();
            var count = await _db.Author.CountAsync(a => authorIds.Contains(a.AuthorId));

            if (count != authorIds.Count)
            {
                return BadRequest("One or more authors do not exist.");
            }

            book.Title = dto.Title;
            book.Isbn = dto.Isbn;
            book.Rating = dto.Rating;
            book.ReleaseYear = dto.ReleaseYear;

            book.BookAuthors.Clear();
            foreach (var authorId in authorIds)
            {
                book.BookAuthors.Add(new BookAuthor { AuthorId = authorId });
            }

            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
