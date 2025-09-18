using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechInterview.Api.Data;
using TechInterview.Api.Models;

namespace TechInterview.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _db;
    public BooksController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var items = await _db.Books
            //.Include(b => b.XXXXX) // falta un Include de una propiedad
            .OrderBy(b => b.BookId)
            .ToListAsync();

        var dto = items.Select(b => new {
            b.BookId,
            b.Title,
            b.Price,
            Published = b.PublishedOn,
            AuthorName = b.Author != null ? b.Author.Name : null
        });

        return Ok(dto);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var b = await _db.Books
            .Include(x => x.Author)
            .FirstOrDefaultAsync(x => x.BookId == id);

        return b is null ? NotFound() : Ok(new {
            b.BookId, b.Title, b.Price, Published = b.PublishedOn, AuthorName = b.Author!.Name
        });
    }

    public record CreateBookDto(string Title, decimal Price, DateTime? PublishedOn, int AuthorId);

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateBookDto input)
    {
        if (!await _db.Authors.AnyAsync(a => a.AuthorId == input.AuthorId))
            return BadRequest("Author not found");

        var entity = new Book {
            Title = input.Title,
            Price = input.Price,
            PublishedOn = input.PublishedOn,
            AuthorId = input.AuthorId
        };

        _db.Books.Add(entity);
        _db.SaveChangesAsync(); //Es una llamada async

        return CreatedAtAction(nameof(GetById), new { id = entity.BookId }, entity);
    }
}