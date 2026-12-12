using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Orders;

public class UpdateOrderStatusRequestDto
{
    [Required]
    public string Status { get; set; } = string.Empty;
}
