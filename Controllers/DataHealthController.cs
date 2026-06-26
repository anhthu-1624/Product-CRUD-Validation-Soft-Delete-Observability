// Controllers/DataHealthController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AspNetWeek5.Mvc.Data;
using AspNetWeek5.Mvc.ViewModels;

namespace AspNetWeek5.Mvc.Controllers;

public class DataHealthController : Controller
{
    private readonly AppDbContext _context;

    public DataHealthController(AppDbContext context)
    {
        _context = context;
    }


    public async Task<IActionResult> Index()
{
    var checks = new List<DataHealthCheck>();

    // 1. Tổng số sách
    var totalBooks = await _context.Books.IgnoreQueryFilters().AsNoTracking().CountAsync();
    checks.Add(new DataHealthCheck
    {
        Check    = "Tổng số sách (bao gồm đã xóa)",
        Expected = "> 0",
        Actual   = totalBooks.ToString(),
        Status   = totalBooks > 0 ? "OK" : "FAIL",
        Note     = "Kiểm tra DB có dữ liệu"
    });

    // 2. Sách đang active
    var activeBooks = await _context.Books.AsNoTracking().CountAsync();
    checks.Add(new DataHealthCheck
    {
        Check    = "Sách active (chưa xóa)",
        Expected = "> 0",
        Actual   = activeBooks.ToString(),
        Status   = activeBooks > 0 ? "OK" : "FAIL",
        Note     = "Soft-delete filter hoạt động đúng"
    });

    // 3. Sách đã soft-delete
    var deletedBooks = await _context.Books.IgnoreQueryFilters().AsNoTracking().CountAsync(b => b.IsDeleted);
    checks.Add(new DataHealthCheck
    {
        Check    = "Sách đã xóa mềm",
        Expected = "≥ 0",
        Actual   = deletedBooks.ToString(),
        Status   = "OK",
        Note     = "Số lượng bản ghi IsDeleted = true"
    });

    // 4. Sách hết hàng
    var outOfStock = await _context.Books.AsNoTracking().CountAsync(b => b.Stock == 0);
    checks.Add(new DataHealthCheck
    {
        Check    = "Sách hết hàng (Stock = 0)",
        Expected = "< tổng sách",
        Actual   = outOfStock.ToString(),
        Status   = outOfStock < activeBooks ? "OK" : "WARN",
        Note     = "Cảnh báo nếu toàn bộ sách hết hàng"
    });

    // 5. Có category
    var categoryCount = await _context.Books
        .AsNoTracking()
        .Select(b => b.Category)
        .Distinct()
        .CountAsync();
    checks.Add(new DataHealthCheck
    {
        Check    = "Số danh mục",
        Expected = "> 0",
        Actual   = categoryCount.ToString(),
        Status   = categoryCount > 0 ? "OK" : "FAIL",
        Note     = "Kiểm tra phân loại sách"
    });

    return View(new DataHealthViewModel { Checks = checks });
}
}