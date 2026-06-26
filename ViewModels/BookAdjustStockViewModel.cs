using System.ComponentModel.DataAnnotations;

namespace AspNetWeek5.Mvc.ViewModels;
public class BookAdjustStockViewModel
{
    public int Id { get; set; }
    public string BookCode { get; set; } = "";
    public string Title { get; set; } = "";
    public int CurrentStock { get; set; }
    public int MinStock { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập số lượng điều chỉnh")]
    [Range(-9999, 9999, ErrorMessage = "Số lượng điều chỉnh phải từ -9999 đến 9999")]
    [Display(Name = "Số lượng điều chỉnh")]
    public int Adjustment { get; set; }

    [Required]
    public byte[] RowVersion { get; set; } = [];
}