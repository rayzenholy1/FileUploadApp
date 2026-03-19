using System.ComponentModel.DataAnnotations;

namespace FileUploadApp.Models;

public class ProductPhoto
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    [Required]
    [MaxLength(500)]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string StoredFileName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string ContentType { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public bool IsMain { get; set; }

    public int SortOrder { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
