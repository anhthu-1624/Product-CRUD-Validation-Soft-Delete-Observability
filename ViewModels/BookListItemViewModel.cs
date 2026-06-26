using System.ComponentModel.DataAnnotations;

namespace AspNetWeek5.Mvc.ViewModels;

public class BookListItemViewModel
{
    public int Id { get; set; }
    public string BookCode { get; set; } = "";
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int MinStock { get; set; }
    public string? Genre { get; set; }
    public string? Publisher { get; set; }
    public string PriceText => Price.ToString("N0") + " ₫";
    public DateTime CreatedAt { get; set; }
    public string StockStatus => Stock == 0 ? "Hết hàng"
                               : Stock <= MinStock ? "Sắp hết"
                               : "Còn hàng";
    public string StockStatusClass => Stock == 0 ? "danger"
                                    : Stock <= MinStock ? "warning"
                                    : "success";
}