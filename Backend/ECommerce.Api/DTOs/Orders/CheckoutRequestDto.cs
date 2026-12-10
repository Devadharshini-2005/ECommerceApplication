
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Orders;

public class CheckoutRequestDto
{
    [Required]
    [StringLength(100)]
    public string ShippingFullName { get; set; } = string.Empty;

    [Required]
    [Phone]
    [StringLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string AddressLine1 { get; set; } = string.Empty;

    [StringLength(200)]
    public string? AddressLine2 { get; set; }

    [Required]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string State { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string PostalCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Country { get; set; } = "India";

    [Required]
    [RegularExpression(
        "^(UPI|Card|CashOnDelivery)$",
        ErrorMessage = "Payment method must be UPI, Card, or CashOnDelivery.")]
    public string PaymentMethod { get; set; } = string.Empty;
}
