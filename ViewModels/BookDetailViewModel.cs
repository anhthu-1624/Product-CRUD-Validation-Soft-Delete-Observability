using System.ComponentModel.DataAnnotations;

namespace AspNetWeek5.Mvc.ViewModels;
public class BookDetailViewModel
{
    public int Id { get; set; }
    public string BookCode { get; set; } = "";
    public string Isbn { get; set; } = "";
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string? Genre { get; set; }
    public string? Publisher { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int MinStock { get; set; }
    public DateTime? PublishedDate { get; set; }
    public string? CategoryName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }   // ← đổi UpdatedAt → LastUpdatedAt

    public string PriceText => Price.ToString("N0") + " ₫";
    public string InventoryValueText => (Price * Stock).ToString("N0") + " ₫";
    public string PublishedDateText => PublishedDate.HasValue
        ? PublishedDate.Value.ToString("dd/MM/yyyy") : "—";
    public string UpdatedText => UpdatedAt.ToString("dd/MM/yyyy HH:mm");
    public string StockStatus => Stock == 0 ? "Hết hàng"
                               : Stock <= MinStock ? "Sắp hết"
                               : "Còn hàng";
    public string ReorderSuggestion => Stock <= MinStock
        ? $"Nên nhập thêm ít nhất {MinStock * 2 - Stock} cuốn" : "";
}