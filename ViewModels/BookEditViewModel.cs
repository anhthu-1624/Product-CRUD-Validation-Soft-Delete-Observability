using System.ComponentModel.DataAnnotations;

namespace AspNetWeek5.Mvc.ViewModels;

public class BookEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã sách không được để trống")]
    [StringLength(20, ErrorMessage = "Mã sách tối đa 20 ký tự")]
    [RegularExpression(@"^BK-\d{4}$", ErrorMessage = "Mã sách phải có định dạng BK-XXXX (VD: BK-0009)")]
    [Display(Name = "Mã sách (BookCode)")]
    public string BookCode { get; set; } = "";

    [Required(ErrorMessage = "ISBN không được để trống")]
    [StringLength(20, ErrorMessage = "ISBN tối đa 20 ký tự")]
    [Display(Name = "ISBN")]
    public string Isbn { get; set; } = "";

    [Required(ErrorMessage = "Tên sách không được để trống")]
    [StringLength(200, ErrorMessage = "Tên sách tối đa 200 ký tự")]
    [Display(Name = "Tên sách")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Tác giả không được để trống")]
    [StringLength(150, ErrorMessage = "Tên tác giả tối đa 150 ký tự")]
    [Display(Name = "Tác giả")]
    public string Author { get; set; } = "";

    [StringLength(100, ErrorMessage = "Thể loại tối đa 100 ký tự")]
    [Display(Name = "Thể loại")]
    public string? Genre { get; set; }

    [StringLength(150, ErrorMessage = "Nhà xuất bản tối đa 150 ký tự")]
    [Display(Name = "Nhà xuất bản")]
    public string? Publisher { get; set; }

    [Required(ErrorMessage = "Giá không được để trống")]
    [Range(0, 100_000_000, ErrorMessage = "Giá phải từ 0 đến 100,000,000")]
    [Display(Name = "Giá (₫)")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Số lượng tồn kho không được để trống")]
    [Range(0, 9999, ErrorMessage = "Tồn kho phải từ 0 đến 9999")]
    [Display(Name = "Tồn kho")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "Tồn kho tối thiểu không được để trống")]
    [Range(0, 9999, ErrorMessage = "Tồn kho tối thiểu phải từ 0 đến 9999")]
    [Display(Name = "Tồn kho tối thiểu")]
    public int MinStock { get; set; }

    [Display(Name = "Ngày xuất bản")]
    public DateTime? PublishedDate { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn thể loại")]
    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }

    [Required]
    public byte[] RowVersion { get; set; } = [];
}