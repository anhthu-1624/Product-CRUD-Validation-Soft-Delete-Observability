using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AspNetWeek5.Mvc.Models;

public class Book
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string Isbn { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Author { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Genre { get; set; }

    [StringLength(150)]
    public string? Publisher { get; set; }

    [Required]
    [StringLength(20)]
    [RegularExpression(@"^BK-\d{4,}$", ErrorMessage = "BookCode phải có dạng BK-xxxx (vd: BK-0001).")]
    public string BookCode { get; set; } = string.Empty;

    [Range(0, 100000000, ErrorMessage = "Price phải >= 0.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Stock không được âm.")]
    public int Stock { get; set; }

    [Range(0, int.MaxValue)]
    public int MinStock { get; set; }

    public DateTime? PublishedDate { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    // Audit fields (Lab05)
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Soft delete (Lab05)
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    // Concurrency (Lab05)
    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}