namespace AspNetWeek5.Mvc.ViewModels;

public class HomeIndexViewModel
{
    // ── Tổng quan ──────────────────────────────────────────────────────
    public int TotalBooks { get; set; }
    public int ActiveBooks { get; set; }
    public int DeletedBooks { get; set; }

    // ── Hôm nay ────────────────────────────────────────────────────────
    public int CreatedToday { get; set; }
    public int UpdatedToday { get; set; }

    // ── Cần chú ý ──────────────────────────────────────────────────────
    public int LowStockBooks { get; set; }
    public int OutOfStockBooks { get; set; }

    // ── Thống kê theo danh mục ─────────────────────────────────────────
    public List<CategoryStatViewModel> CategoryStats { get; set; } = [];

    // ── Sách tồn kho thấp (top 5) ──────────────────────────────────────
    public List<BookListItemViewModel> LowStockList { get; set; } = [];

    // ── Hoạt động hôm nay (top 5) ──────────────────────────────────────
    public List<BookListItemViewModel> RecentBooks { get; set; } = [];
}

public class CategoryStatViewModel
{
    public string CategoryName { get; set; } = "";
    public int BookCount { get; set; }
    public decimal TotalValue { get; set; }
}