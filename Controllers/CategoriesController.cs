using AspNetWeek5.Mvc.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspNetWeek5.Mvc.Controllers;

public class CategoriesController : Controller
{
    private readonly AppDbContext _context;
    private readonly ILogger<CategoriesController> _logger;

    public CategoriesController(AppDbContext context, ILogger<CategoriesController> logger)
    {
        _context = context;
        _logger  = logger;
    }

    // GET: /Categories
    public async Task<IActionResult> Index()
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new
            {
                c.Id,
                c.Name,
                BookCount = c.Books.Count(b => !b.IsDeleted)
            })
            .ToListAsync();

        return View(categories);
    }
}