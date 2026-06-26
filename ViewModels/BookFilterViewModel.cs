using System.ComponentModel.DataAnnotations;

namespace AspNetWeek5.Mvc.ViewModels;
public class BookFilterViewModel
{
    public string? Keyword { get; set; }
    public string? StockStatus { get; set; }
    public string? Genre { get; set; }
    public IEnumerable<BookListItemViewModel> Results { get; set; }
        = Enumerable.Empty<BookListItemViewModel>();
    public bool HasSearched { get; set; } = false;
}
