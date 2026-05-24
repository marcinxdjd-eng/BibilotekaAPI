using BibliotekaAPI.Data;
using BibliotekaAPI.DTOs;
using BibliotekaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotekaAPI.Controllers
{
    [ApiController]
    [Route("copies")]
    public class CopiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CopiesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CopyResponseDto>>> GetAll()
        {
            var copies = await _context.Copies
                .Select(c => new CopyResponseDto
                {
                    Id = c.Id,
                    BookId = c.BookId
                })
                .ToListAsync();

            return Ok(copies);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CopyResponseDto>> GetById(int id)
        {
            var copy = await _context.Copies.FindAsync(id);

            if (copy == null)
                return NotFound();

            return Ok(new CopyResponseDto
            {
                Id = copy.Id,
                BookId = copy.BookId
            });
        }

        [HttpPost]
        public async Task<ActionResult<CopyResponseDto>> Create(CopyCreateDto dto)
        {
            var book = await _context.Books.FindAsync(dto.BookId);

            if (book == null)
                return BadRequest("Book does not exist.");

            var copy = new Copy
            {
                BookId = dto.BookId
            };

            _context.Copies.Add(copy);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = copy.Id }, new CopyResponseDto
            {
                Id = copy.Id,
                BookId = copy.BookId
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CopyUpdateDto dto)
        {
            var copy = await _context.Copies.FindAsync(id);

            if (copy == null)
                return NotFound();

            var book = await _context.Books.FindAsync(dto.BookId);

            if (book == null)
                return BadRequest("Book does not exist.");

            copy.BookId = dto.BookId;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var copy = await _context.Copies.FindAsync(id);

            if (copy == null)
                return NotFound();

            _context.Copies.Remove(copy);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}