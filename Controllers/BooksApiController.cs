using AspNetWeek5.Mvc.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspNetWeek5.Mvc.Controllers;

[ApiController]
[Route("api/books")]
public class BooksApiController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<BooksApiController> _logger;

    public BooksApiController(AppDbContext context, ILogger<BooksApiController> logger)
    {
        _context = context;
        _logger  = logger;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book is null)
        {
            var traceId = HttpContext.TraceIdentifier;
            _logger.LogWarning("API Book not found | BookId={BookId} TraceId={TraceId}", id, traceId);

            var problem = new ProblemDetails
            {
                Title    = "Không tìm thấy sách",
                Status   = StatusCodes.Status404NotFound,
                Detail   = $"Không tìm thấy sách với Id = {id} trong hệ thống.",
                Instance = HttpContext.Request.Path
            };
            problem.Extensions["errorCode"] = "BOOK_NOT_FOUND";
            problem.Extensions["traceId"]   = traceId;
            return NotFound(problem);
        }

        return Ok(new
        {
            book.Id, book.BookCode, book.Isbn, book.Title,
            book.Author, book.Genre, book.Publisher, book.Price,
            book.Stock, Category = book.Category?.Name
        });
    }
}