using BookService.Data;
using BookService.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookService.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly BookDbContext _db;

    public BooksController(BookDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<BookResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var books = await _db.Books.AsNoTracking().AsQueryable().ToListAsync(cancellationToken);

        return Ok(books.Select(BookResponse.CreateResponse).ToList());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var book = await _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

        return book is null ? NotFound() : Ok(BookResponse.CreateResponse(book));
    }
}