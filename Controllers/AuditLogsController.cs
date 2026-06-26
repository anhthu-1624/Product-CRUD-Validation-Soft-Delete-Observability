using AspNetWeek5.Mvc.Data;
using AspNetWeek5.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspNetWeek5.Mvc.Controllers;

public class AuditLogsController : Controller
{
    private readonly AppDbContext _context;

    public AuditLogsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var books = await _context.Books
            .IgnoreQueryFilters()
            .AsNoTracking()
            .OrderByDescending(b => b.UpdatedAt)
            .Select(b => new AuditLogItemViewModel
            {
                Id            = b.Id,
                BookCode      = b.BookCode,
                Title         = b.Title,
                CreatedAt     = b.CreatedAt,
                UpdatedAt   = b.UpdatedAt ?? DateTime.UtcNow,
                DeletedAt     = b.DeletedAt,
                IsDeleted     = b.IsDeleted,
                Status        = b.IsDeleted ? "Đã xóa" : "Đang hoạt động"
            })
            .ToListAsync();

        return View(books);
    }
}