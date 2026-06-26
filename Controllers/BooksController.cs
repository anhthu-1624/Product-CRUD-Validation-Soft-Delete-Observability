using AspNetWeek5.Mvc.Data;
using AspNetWeek5.Mvc.Services;
using AspNetWeek5.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspNetWeek5.Mvc.Controllers;

public class BooksController : Controller
{
    private readonly IBookService       _bookService;
    private readonly AppDbContext       _context;
    private readonly ILogger<BooksController> _logger;

    public BooksController(
        IBookService bookService,
        AppDbContext context,
        ILogger<BooksController> logger)
    {
        _bookService = bookService;
        _context     = context;
        _logger      = logger;
    }

     public async Task<IActionResult> Index(
    string? keyword, string? genre, string? stock, string? sortBy,
    int page = 1, int pageSize = 10)
{
    var result = await _bookService.GetBookListAsync(
        keyword ?? "", genre ?? "", stock ?? "", sortBy ?? "", page, pageSize);

    return View(result);
}

       public async Task<IActionResult> Detail(int id)
    {
        var book = await _bookService.GetDetailAsync(id);
        if (book is null)
        {
            _logger.LogWarning("Detail: Book not found. BookId={BookId}", id);
            return NotFound();
        }
        return View(book);
    }

       public async Task<IActionResult> Create()
{
    var model = new BookCreateViewModel
    {
        BookCode = $"BOOK-{DateTime.UtcNow:yyyyMMddHHmmss}"
    };

    ViewBag.Categories = await _context.Categories
        .AsNoTracking()
        .OrderBy(c => c.Name)
        .ToListAsync();

    return View(model);
}

    [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(BookCreateViewModel model)
{
    if (!ModelState.IsValid)
    {
        ViewBag.Categories = await _context.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        return View(model);
    }

    try
    {
        await _bookService.CreateAsync(model);
    }
    catch (InvalidOperationException ex)
    {
        ModelState.AddModelError(nameof(model.BookCode), ex.Message);
        ViewBag.Categories = await _context.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        return View(model);
    }

    TempData["Success"] = "Đã thêm sách thành công.";
    return RedirectToAction(nameof(Index));
}
    // ═══════════════════════════════════════════════
    //  EDIT GET
    // ═══════════════════════════════════════════════
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _bookService.GetEditAsync(id);
        if (model is null)
        {
            _logger.LogWarning("Edit GET: Book not found. BookId={BookId}", id);
            return NotFound();
        }
        ViewBag.Categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();
        return View(model);
    }

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(BookEditViewModel model)
{
    if (!ModelState.IsValid)
    {
        ViewBag.Categories = await _context.Categories
            .AsNoTracking().OrderBy(c => c.Name).ToListAsync();   // ← thêm dòng này
        return View(model);
    }

    try
    {
        await _bookService.UpdateAsync(model);
    }
    catch (InvalidOperationException ex)
    {
        ModelState.AddModelError(nameof(model.BookCode), ex.Message);
        ViewBag.Categories = await _context.Categories
            .AsNoTracking().OrderBy(c => c.Name).ToListAsync();   // ← thêm dòng này
        return View(model);
    }
    catch (DbUpdateConcurrencyException)
    {
        _logger.LogWarning("Concurrency conflict on Edit. BookId={BookId}", model.Id);
        ModelState.AddModelError(string.Empty,
            "Dữ liệu đã bị thay đổi bởi người khác. Vui lòng tải lại trang và thử lại.");
        ViewBag.Categories = await _context.Categories
            .AsNoTracking().OrderBy(c => c.Name).ToListAsync();   // ← thêm dòng này
        return View(model);
    }

    TempData["Success"] = "Đã cập nhật sách thành công.";
    return RedirectToAction(nameof(Index));
}

     public async Task<IActionResult> Delete(int id)
    {
        var book = await _bookService.GetDetailAsync(id);
        if (book is null)
        {
            _logger.LogWarning("Delete GET: Book not found. BookId={BookId}", id);
            return NotFound();
        }
        return View(book);
    }

     [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ok = await _bookService.SoftDeleteAsync(id);
        if (!ok)
        {
            _logger.LogWarning("SoftDelete: Book not found. BookId={BookId}", id);
            return NotFound();
        }

        TempData["Success"] = "Đã xóa sách (có thể khôi phục từ Thùng rác).";
        return RedirectToAction(nameof(Index));
    }

        public async Task<IActionResult> Trash()
    {
        var items = await _bookService.GetTrashAsync();
        return View(items);
    }
public async Task<IActionResult> Filter(string? keyword, string? stockStatus, string? genre)
{
    var query = _context.Books
        .AsNoTracking()                    
        .Where(b => !b.IsDeleted)         
        .AsQueryable();

    // Điều kiện 1: tìm theo keyword (title hoặc author hoặc bookCode)
    if (!string.IsNullOrWhiteSpace(keyword))
    {
        var kw = keyword.Trim().ToLower();
        query = query.Where(b =>
            b.Title.ToLower().Contains(kw) ||
            b.Author.ToLower().Contains(kw) ||
            b.BookCode.ToLower().Contains(kw));
    }

    // Điều kiện 2: lọc theo tình trạng tồn kho
    if (!string.IsNullOrWhiteSpace(stockStatus))
    {
        query = stockStatus switch
        {
            "low"  => query.Where(b => b.Stock <= b.MinStock),
            "ok"   => query.Where(b => b.Stock > b.MinStock),
            _      => query
        };
    }

    // Điều kiện 3: lọc theo thể loại
    if (!string.IsNullOrWhiteSpace(genre))
    {
        query = query.Where(b => b.Genre == genre);
    }

    var results = await query
        .OrderBy(b => b.Title)
        .Select(b => new BookListItemViewModel
        {
            Id       = b.Id,
            BookCode = b.BookCode,
            Title    = b.Title,
            Author   = b.Author,
            Price    = b.Price,
            Stock    = b.Stock,
            MinStock = b.MinStock,
            Genre    = b.Genre
        })
        .ToListAsync();

    // Lấy danh sách genre cho dropdown
    var genres = await _context.Books
        .AsNoTracking()
        .Where(b => !b.IsDeleted && b.Genre != null)
        .Select(b => b.Genre!)
        .Distinct()
        .OrderBy(g => g)
        .ToListAsync();

    ViewBag.Genres = genres;

    var vm = new BookFilterViewModel
    {
        Keyword     = keyword,
        StockStatus = stockStatus,
        Genre       = genre,
        Results     = results,
        HasSearched = !string.IsNullOrWhiteSpace(keyword)
                   || !string.IsNullOrWhiteSpace(stockStatus)
                   || !string.IsNullOrWhiteSpace(genre)
    };

    return View(vm);
}
[HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restore(int id)
    {
        var ok = await _bookService.RestoreAsync(id);
        if (!ok)
        {
            _logger.LogWarning("Restore: Book not found. BookId={BookId}", id);
            return NotFound();
        }

        TempData["Success"] = "Đã khôi phục sách thành công.";
        return RedirectToAction(nameof(Trash));
    }
    // GET: /Books/AdjustStock/1
public async Task<IActionResult> AdjustStock(int id)
{
    var book = await _context.Books
        .AsNoTracking()
        .FirstOrDefaultAsync(b => b.Id == id);

    if (book is null)
    {
        _logger.LogWarning("AdjustStock GET: Book not found. BookId={BookId}", id);
        return NotFound();
    }

    var vm = new BookAdjustStockViewModel
    {
        Id           = book.Id,
        BookCode     = book.BookCode,
        Title        = book.Title,
        CurrentStock = book.Stock,
        MinStock     = book.MinStock,
        RowVersion   = book.RowVersion
    };

    return View(vm);
}

// POST: /Books/AdjustStock/1
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> AdjustStock(int id, BookAdjustStockViewModel vm)
{
    if (!ModelState.IsValid)
        return View(vm);

    var book = await _context.Books
        .FirstOrDefaultAsync(b => b.Id == id);

    if (book is null)
        return NotFound();

    // Kiểm tra nghiệp vụ: không cho Stock xuống dưới 0
    var newStock = book.Stock + vm.Adjustment;
    if (newStock < 0)
    {
        ModelState.AddModelError("Adjustment",
            $"Không hợp lệ: tồn kho hiện tại là {book.Stock}, " +
            $"không thể giảm thêm {Math.Abs(vm.Adjustment)}.");
        vm.CurrentStock = book.Stock;
        return View(vm);
    }

    // Gán RowVersion để EF Core phát hiện conflict
    _context.Entry(book).Property(b => b.RowVersion).OriginalValue = vm.RowVersion;

    book.Stock         = newStock;
    book.UpdatedAt = DateTime.UtcNow;

    try
    {
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "AdjustStock thành công | BookId={BookId} BookCode={BookCode} " +
            "Adjustment={Adjustment} NewStock={NewStock} UpdatedAt={UpdatedAt}",
            book.Id, book.BookCode, vm.Adjustment, newStock, book.UpdatedAt);

        TempData["Success"] =
            $"Đã điều chỉnh tồn kho {book.Title}: " +
            $"{(vm.Adjustment >= 0 ? "+" : "")}{vm.Adjustment} → còn {newStock}";

        return RedirectToAction(nameof(Detail), new { id });
    }
    catch (DbUpdateConcurrencyException)
    {
        var entry      = _context.ChangeTracker.Entries().First();
        var dbValues   = await entry.GetDatabaseValuesAsync();

        _logger.LogWarning(
            "AdjustStock concurrency conflict | BookId={BookId} BookCode={BookCode}",
            book.Id, book.BookCode);

        if (dbValues is null)
        {
            ModelState.AddModelError("", "Sách này đã bị xóa bởi người dùng khác.");
        }
        else
        {
            var dbBook = dbValues.ToObject() as AspNetWeek5.Mvc.Models.Book;
            ModelState.AddModelError("",
                $"⚠️ Xung đột dữ liệu: người dùng khác vừa thay đổi tồn kho thành " +
                $"{dbBook?.Stock}. Vui lòng tải lại trang và thử lại.");
            vm.CurrentStock = dbBook?.Stock ?? vm.CurrentStock;
            vm.RowVersion   = dbValues.GetValue<byte[]>(nameof(AspNetWeek5.Mvc.Models.Book.RowVersion));
        }

        return View(vm);
    }
}
    public async Task<IActionResult> Stats()
{
    var activeBooks = await _context.Books
        .AsNoTracking()
        .Where(b => !b.IsDeleted)
        .ToListAsync();

    var totalBooks      = activeBooks.Count;
    var totalStock      = activeBooks.Sum(b => b.Stock);
    var totalValue      = activeBooks.Sum(b => b.Price * b.Stock);
    var outOfStockCount = activeBooks.Count(b => b.Stock == 0);
    var needReorderCount = activeBooks.Count(b => b.Stock > 0 && b.Stock <= b.MinStock);

    var vm = new BookStatsViewModel
    {
        TotalBooks          = totalBooks,
        TotalStock          = totalStock,
        TotalInventoryValue = totalValue,
        OutOfStockCount     = outOfStockCount,
        NeedReorderCount    = needReorderCount
    };

    ViewBag.UrgentBooks = activeBooks
        .Where(b => b.Stock <= b.MinStock)
        .OrderBy(b => b.Stock)
        .Select(b => new BookListItemViewModel
        {
            Id       = b.Id,
            BookCode = b.BookCode,
            Title    = b.Title,
            Author   = b.Author,
            Price    = b.Price,
            Stock    = b.Stock,
            MinStock = b.MinStock,
            Genre    = b.Genre
        })
        .ToList();

    ViewBag.TopExpensive = activeBooks
        .OrderByDescending(b => b.Price)
        .Take(6)
        .Select(b => new BookListItemViewModel
        {
            Id       = b.Id,
            BookCode = b.BookCode,
            Title    = b.Title,
            Author   = b.Author,
            Price    = b.Price,
            Stock    = b.Stock,
            MinStock = b.MinStock,
            Genre    = b.Genre
        })
        .ToList();

    return View(vm);
}
}