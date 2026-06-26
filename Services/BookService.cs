using AspNetWeek5.Mvc.Data;
using AspNetWeek5.Mvc.Models;
using AspNetWeek5.Mvc.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AspNetWeek5.Mvc.Services;

public class BookService : IBookService
{
    private readonly AppDbContext           _context;
    private readonly ILogger<BookService>   _logger;

    public BookService(AppDbContext context, ILogger<BookService> logger)
    {
        _context = context;
        _logger  = logger;
    }

    // ───────────────────────── LIST ─────────────────────────
    public async Task<List<BookListItemViewModel>> GetActiveBooksAsync()
    {
        return await _context.Books
            .AsNoTracking()
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new BookListItemViewModel
            {
                Id          = b.Id,
                BookCode    = b.BookCode,
                Title       = b.Title,
                Author      = b.Author,
                Genre       = b.Genre,
                Price       = b.Price,
                Stock       = b.Stock,
                CreatedAt   = b.CreatedAt
            })
            .ToListAsync();
    }

    // ───────────────────────── DETAIL ───────────────────────
    public async Task<BookDetailViewModel?> GetDetailAsync(int id)
    {
        var book = await _context.Books
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book is null) return null;

        return new BookDetailViewModel
        {
            Id            = book.Id,
            BookCode      = book.BookCode,
            Isbn          = book.Isbn,
            Title         = book.Title,
            Author        = book.Author,
            Genre         = book.Genre,
            Publisher     = book.Publisher,
            Price         = book.Price,
            Stock         = book.Stock,
            MinStock      = book.MinStock,
            PublishedDate = book.PublishedDate,
            CreatedAt     = book.CreatedAt,
            UpdatedAt       = book.UpdatedAt ?? DateTime.UtcNow,
        };
    }

    // ───────────────────────── CREATE ───────────────────────
    public async Task CreateAsync(BookCreateViewModel model)
    {
        var book = new Book
        {
            BookCode      = model.BookCode,
            Isbn          = model.Isbn,
            Title         = model.Title,
            Author        = model.Author,
            Genre         = model.Genre,
            Publisher     = model.Publisher,
            Price         = model.Price,
            Stock         = model.Stock,
            MinStock      = model.MinStock,
            PublishedDate = model.PublishedDate,
            CategoryId    = model.CategoryId,
            CreatedAt     = DateTime.UtcNow,
            UpdatedAt     = DateTime.UtcNow
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Book created: {BookCode} – {Title} (Id={Id})",
            book.BookCode, book.Title, book.Id);
    }

    // ───────────────────────── GET EDIT ─────────────────────
    public async Task<BookEditViewModel?> GetEditAsync(int id)
    {
        var book = await _context.Books
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book is null) return null;

        return new BookEditViewModel
        {
            Id            = book.Id,
            BookCode      = book.BookCode,
            Isbn          = book.Isbn,
            Title         = book.Title,
            Author        = book.Author,
            Genre         = book.Genre,
            Publisher     = book.Publisher,
            Price         = book.Price,
            Stock         = book.Stock,
            MinStock      = book.MinStock,
            PublishedDate = book.PublishedDate,
            CategoryId    = book.CategoryId,
            RowVersion    = book.RowVersion
            
        };
    }

    // ───────────────────────── UPDATE ───────────────────────
    public async Task UpdateAsync(BookEditViewModel model)
    {
        var book = await _context.Books
            .FirstOrDefaultAsync(b => b.Id == model.Id)
            ?? throw new KeyNotFoundException($"Book {model.Id} not found.");

        book.BookCode      = model.BookCode;
        book.Isbn          = model.Isbn;
        book.Title         = model.Title;
        book.Author        = model.Author;
        book.Genre         = model.Genre;
        book.Publisher     = model.Publisher;
        book.Price         = model.Price;
        book.Stock         = model.Stock;
        book.MinStock      = model.MinStock;
        book.PublishedDate = model.PublishedDate;
        book.CategoryId    = model.CategoryId;
        book.UpdatedAt     = DateTime.UtcNow;

        // Concurrency: gắn RowVersion từ hidden field vào entry
        _context.Entry(book).Property(b => b.RowVersion).OriginalValue = model.RowVersion;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Book updated: {BookCode} – {Title} (Id={Id})",
            book.BookCode, book.Title, book.Id);
    }

    // ───────────────────────── SOFT DELETE ──────────────────
    public async Task<bool> SoftDeleteAsync(int id)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book is null) return false;

        book.DeletedAt = DateTime.UtcNow;
        book.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        _logger.LogWarning(
            "Book soft-deleted: {BookCode} – {Title} (Id={Id})",
            book.BookCode, book.Title, book.Id);

        return true;
    }

    // ───────────────────────── TRASH ────────────────────────
    public async Task<List<BookTrashItemViewModel>> GetTrashAsync()
    {
        return await _context.Books
            .IgnoreQueryFilters()           // bỏ global filter IsDeleted
            .AsNoTracking()
            .Where(b => b.DeletedAt != null)
            .OrderByDescending(b => b.DeletedAt)
            .Select(b => new BookTrashItemViewModel
            {
                Id        = b.Id,
                BookCode  = b.BookCode,
                Title     = b.Title,
                Author    = b.Author,
                DeletedAt = b.DeletedAt!.Value
            })
            .ToListAsync();
    }

    // ───────────────────────── RESTORE ──────────────────────
    public async Task<bool> RestoreAsync(int id)
    {
        var book = await _context.Books
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book is null) return false;

        book.DeletedAt = null;
        book.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Book restored: {BookCode} – {Title} (Id={Id})",
            book.BookCode, book.Title, book.Id);

        return true;
    }
    public async Task<List<BookListItemViewModel>> GetBookListAsync()
{
    return await _context.Books
        .AsNoTracking()
        .Where(b => !b.IsDeleted)
        .OrderBy(b => b.Title)
        .Select(b => new BookListItemViewModel
        {
            Id        = b.Id,
            BookCode  = b.BookCode,
            Title     = b.Title,
            Author    = b.Author,
            Publisher = b.Publisher,
            Genre     = b.Genre,
            Price     = b.Price,
            Stock     = b.Stock,
            MinStock  = b.MinStock
        })
        .ToListAsync();
}
    public async Task<PagedResult<BookListItemViewModel>> GetBookListAsync(
    string keyword, string genre, string stock, string sortBy, int page, int pageSize)
{
    var query = _context.Books
        .AsNoTracking()
        .Where(b => !b.IsDeleted)
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(keyword))
    {
        var kw = keyword.Trim().ToLower();
        query = query.Where(b =>
            b.Title.ToLower().Contains(kw) ||
            b.Author.ToLower().Contains(kw));
    }

    if (!string.IsNullOrWhiteSpace(genre))
        query = query.Where(b => b.Genre == genre);

    if (stock == "ok")
        query = query.Where(b => b.Stock > b.MinStock);
    else if (stock == "low")
        query = query.Where(b => b.Stock <= b.MinStock);

    query = sortBy switch
    {
        "newest" => query.OrderByDescending(b => b.CreatedAt),
        "price"  => query.OrderBy(b => b.Price),
        _        => query.OrderBy(b => b.Title)
    };

    var total = await query.CountAsync();

    var items = await query
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(b => new BookListItemViewModel
        {
            Id        = b.Id,
            BookCode  = b.BookCode,
            Title     = b.Title,
            Author    = b.Author,
            Publisher = b.Publisher,
            Genre     = b.Genre,
            Price     = b.Price,
            Stock     = b.Stock,
            MinStock  = b.MinStock,
            CreatedAt = b.CreatedAt
        })
        .ToListAsync();

    return new PagedResult<BookListItemViewModel>
    {
        Items      = items,
        TotalItems = total,
        Page       = page,
        PageSize   = pageSize
    };
}
}