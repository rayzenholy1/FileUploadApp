using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FileUploadApp.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public ICollection<ProductPhoto> Photos { get; set; } = new List<ProductPhoto>();

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
