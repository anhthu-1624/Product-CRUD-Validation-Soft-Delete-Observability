using System.ComponentModel.DataAnnotations;

namespace AspNetWeek5.Mvc.ViewModels;
public class BookTrashItemViewModel
{
    public int Id { get; set; }
    public string BookCode { get; set; } = "";
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime? DeletedAt { get; set; }
}