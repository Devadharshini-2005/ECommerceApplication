
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Cart;

public class AddToCartRequestDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; } = 1;
}
