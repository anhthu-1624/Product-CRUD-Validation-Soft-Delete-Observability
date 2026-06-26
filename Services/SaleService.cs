using AspNetWeek5.Mvc.Data;
using AspNetWeek5.Mvc.Models;
using AspNetWeek5.Mvc.ViewModels;
using Microsoft.EntityFrameworkCore;
using AspNetWeek5.Mvc.Repositories;

namespace AspNetWeek5.Mvc.Services;

public class SaleService : ISaleService
{
    private readonly ISaleRepository _saleRepository;
    private readonly AppDbContext _context;
    private readonly ILogger<SaleService> _logger;

    public SaleService(
        ISaleRepository saleRepository,
        AppDbContext context,
        ILogger<SaleService> logger)
    {
        _saleRepository = saleRepository;
        _context = context;
        _logger = logger;
    }

    public async Task<List<Sale>> GetOrdersAsync()
    {
        return await _saleRepository.GetAllAsync();
    }

    public async Task<Sale?> GetOrderByIdAsync(int id)
    {
        return await _saleRepository.GetByIdAsync(id);
    }

    public async Task CreateOrderAsync(SaleCreateViewModel model)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == model.BookId && !b.IsDeleted);

            if (book is null)
            {
                _logger.LogWarning(
                    "CreateOrder: Book not found or deleted. BookId={BookId}", model.BookId);
                throw new InvalidOperationException("Sách không tồn tại hoặc đã bị xóa.");
            }

            if (book.Stock < model.Quantity)
            {
                _logger.LogWarning(
                    "CreateOrder: Not enough stock. BookId={BookId} Requested={Requested} Available={Available}",
                    book.Id, model.Quantity, book.Stock);
                throw new InvalidOperationException(
                    $"Không đủ hàng: tồn kho hiện tại {book.Stock}, yêu cầu {model.Quantity}.");
            }

            var sale = new Sale
            {
                CreatedAt = DateTime.Now,
                TotalAmount = book.Price * model.Quantity
            };

            sale.SaleItems.Add(new SaleItem
            {
                BookId = book.Id,
                Quantity = model.Quantity,
                UnitPrice = book.Price
            });

            await _saleRepository.AddAsync(sale);
            await _saleRepository.SaveChangesAsync();

            book.Stock -= model.Quantity;
            book.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation(
                "CreateOrder thành công | SaleId={SaleId} BookId={BookId} Quantity={Quantity} TotalAmount={TotalAmount}",
                sale.Id, book.Id, model.Quantity, sale.TotalAmount);
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            _logger.LogError(ex, "CreateOrder thất bại với lỗi không xác định. BookId={BookId}", model.BookId);
            await transaction.RollbackAsync();
            throw;
        }
        catch (InvalidOperationException)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<SaleHistoryViewModel>> GetSaleHistoryAsync()
    {
        var sales = await _saleRepository.GetAllReadOnlyAsync();

        return sales
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new SaleHistoryViewModel
            {
                Id          = s.Id,
                CreatedAt   = s.CreatedAt,
                TotalAmount = s.TotalAmount,
                TotalItems  = s.SaleItems.Sum(si => si.Quantity),
                Items = s.SaleItems.Select(si => new SaleItemRowViewModel
                {
                    BookTitle = si.Book?.Title ?? "",
                    BookCode  = si.Book?.BookCode ?? "",
                    Quantity  = si.Quantity,
                    UnitPrice = si.UnitPrice
                }).ToList()
            }).ToList();
    }
}