using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AspNetWeek5.Mvc.Models;
using AspNetWeek5.Mvc.Services;
using AspNetWeek5.Mvc.ViewModels;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using AspNetWeek5.Mvc.Data;

namespace AspNetWeek5.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly IBookService _bookService;
    private readonly AppDbContext _context;

    public HomeController(IBookService bookService, AppDbContext context)
    {
        _bookService = bookService;
        _context     = context;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateTime.UtcNow.Date;

        var totalBooks   = await _context.Books.IgnoreQueryFilters().AsNoTracking().CountAsync();
        var activeBooks  = await _context.Books.AsNoTracking().CountAsync();
        var deletedBooks = await _context.Books.IgnoreQueryFilters().AsNoTracking().CountAsync(b => b.IsDeleted);
        var createdToday = await _context.Books.AsNoTracking().CountAsync(b => b.CreatedAt.Date == today);
        var updatedToday = await _context.Books.AsNoTracking().CountAsync(b =>
            b.UpdatedAt.HasValue && b.UpdatedAt.Value.Date == today && b.CreatedAt.Date != today);
        var lowStock     = await _context.Books.AsNoTracking().CountAsync(b => b.Stock <= b.MinStock && b.Stock > 0);
        var outOfStock   = await _context.Books.AsNoTracking().CountAsync(b => b.Stock == 0);

        var categoryStats = await _context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .GroupBy(b => b.Category!.Name)
            .Select(g => new CategoryStatViewModel
            {
                CategoryName = g.Key ?? "Chưa phân loại",
                BookCount    = g.Count(),
                TotalValue   = g.Sum(b => b.Price * b.Stock)
            })
            .OrderByDescending(c => c.BookCount)
            .ToListAsync();

        var lowStockList = await _context.Books
            .AsNoTracking()
            .Where(b => b.Stock <= b.MinStock)
            .OrderBy(b => b.Stock)
            .Take(5)
            .Select(b => new BookListItemViewModel
            {
                Id = b.Id, BookCode = b.BookCode, Title = b.Title,
                Author = b.Author, Price = b.Price, Stock = b.Stock,
                MinStock = b.MinStock, Genre = b.Genre
            })
            .ToListAsync();

        var recentBooks = await _context.Books
            .AsNoTracking()
            .Where(b => b.CreatedAt.Date == today ||
                       (b.UpdatedAt.HasValue && b.UpdatedAt.Value.Date == today))
            .OrderByDescending(b => b.UpdatedAt ?? b.CreatedAt)
            .Take(5)
            .Select(b => new BookListItemViewModel
            {
                Id = b.Id, BookCode = b.BookCode, Title = b.Title,
                Author = b.Author, Price = b.Price, Stock = b.Stock,
                MinStock = b.MinStock, Genre = b.Genre
            })
            .ToListAsync();

        var vm = new HomeIndexViewModel
        {
            TotalBooks      = totalBooks,
            ActiveBooks     = activeBooks,
            DeletedBooks    = deletedBooks,
            CreatedToday    = createdToday,
            UpdatedToday    = updatedToday,
            LowStockBooks   = lowStock,
            OutOfStockBooks = outOfStock,
            CategoryStats   = categoryStats,
            LowStockList    = lowStockList,
            RecentBooks     = recentBooks
        };

        return View(vm);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }

    public new IActionResult StatusCode(int code) => View(code);
}