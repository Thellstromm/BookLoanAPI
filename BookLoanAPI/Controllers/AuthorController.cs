using Microsoft.AspNetCore.Mvc;
using BookLoanAPI.Dtos;
using Microsoft.EntityFrameworkCore;
using BookLoanAPI.Data;
using BookLoanAPI.Models;

namespace BookLoanAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorController : ControllerBase
    {
        private readonly BookLoanContext _db;

        public AuthorController(BookLoanContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<AuthorDto>>> GetAll()
        {
            var author = await _db.Author
                .Select(a => new AuthorDto { Id = a.AuthorId, Name = a.Name })
                .ToListAsync();

            return Ok(author);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AuthorDto>> GetById(int id)
        {
            var author = await _db.Author
                .Where(a => id == a.AuthorId)
                .Select(a => new AuthorDto { Id = a.AuthorId, Name = a.Name })
                .FirstOrDefaultAsync();

            if (author == null)
            {
                return NotFound();
            }

            return Ok(author);

        }

        [HttpPost]
        public async Task<ActionResult<AuthorDto>> PostAuthor(CreateAuthorDto dto)
        {
            var author = new Author { Name = dto.Name };

            _db.Author.Add(author);
            await _db.SaveChangesAsync();

            var result = new AuthorDto { Id = author.AuthorId, Name = author.Name };

            return CreatedAtAction(nameof(GetById), new { id = author.AuthorId }, result);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _db.Author
                .FindAsync(id);

            if (author == null)
            {
                return NotFound();
            }

            _db.Author.Remove(author);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAuthor(int id, UpdateAuthor dto)
        {
            var author = await _db.Author
                .FindAsync(id);

            if (author == null)
            {
                return NotFound();
            }

            author.Name = dto.Name;
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
