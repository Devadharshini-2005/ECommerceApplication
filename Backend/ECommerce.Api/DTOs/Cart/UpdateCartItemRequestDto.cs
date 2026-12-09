
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Cart;

public class UpdateCartItemRequestDto
{
    [Range(1, 100)]
    public int Quantity { get; set; }
}
