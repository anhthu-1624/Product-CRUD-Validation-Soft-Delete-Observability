namespace AspNetWeek5.Mvc.ViewModels;

public class AuditLogItemViewModel
{
    public int Id { get; set; }
    public string BookCode { get; set; } = "";
    public string Title { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }
    public string Status { get; set; } = "";
}