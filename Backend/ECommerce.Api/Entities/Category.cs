
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.Entities;

public class Category
{
    public int CategoryId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}
