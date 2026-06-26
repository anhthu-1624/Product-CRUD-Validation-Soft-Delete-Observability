using AspNetWeek5.Mvc.Models;
using AspNetWeek5.Mvc.ViewModels;

namespace AspNetWeek5.Mvc.Services;

public interface ISaleService
{
    Task<List<Sale>> GetOrdersAsync();

    Task<Sale?> GetOrderByIdAsync(int id);

    Task CreateOrderAsync(SaleCreateViewModel model);
    Task<List<SaleHistoryViewModel>> GetSaleHistoryAsync();
}