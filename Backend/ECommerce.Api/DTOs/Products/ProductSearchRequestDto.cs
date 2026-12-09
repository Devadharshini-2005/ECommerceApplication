using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Products;

public class ProductSearchRequestDto
{
    public string? SearchTerm { get; set; }

    public int? CategoryId { get; set; }

    [Range(0, 999999999)]
    public decimal? MinPrice { get; set; }

    [Range(0, 999999999)]
    public decimal? MaxPrice { get; set; }

    public string SortBy { get; set; } = "name";

    public string SortOrder { get; set; } = "asc";

    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}
