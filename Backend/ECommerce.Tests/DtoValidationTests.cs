using System.ComponentModel.DataAnnotations;
using ECommerce.Api.DTOs.Auth;
using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.DTOs.Inventory;
using ECommerce.Api.DTOs.Orders;
using ECommerce.Api.DTOs.Products;
using Xunit;

namespace ECommerce.Tests;

public class DtoValidationTests
{
    [Fact]
    public void RegisterRequest_InvalidEmailAndShortPassword_IsInvalid()
    {
        var request = new RegisterRequestDto { FullName = "User", Email = "not-an-email", Password = "short" };

        var errors = Validate(request);

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(RegisterRequestDto.Email)));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(RegisterRequestDto.Password)));
    }

    [Fact]
    public void LoginRequest_MissingRequiredFields_IsInvalid()
    {
        var errors = Validate(new LoginRequestDto());

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(LoginRequestDto.Email)));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(LoginRequestDto.Password)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddToCartRequest_NonPositiveQuantity_IsInvalid(int quantity)
    {
        var errors = Validate(new AddToCartRequestDto { ProductId = 1, Quantity = quantity });

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(AddToCartRequestDto.Quantity)));
    }

    [Fact]
    public void ProductCreateRequest_NegativePriceAndStock_IsInvalid()
    {
        var request = new ProductCreateDto { ProductName = "Phone", Price = -1m, StockQuantity = -1, CategoryId = 1 };

        var errors = Validate(request);

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(ProductCreateDto.Price)));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(ProductCreateDto.StockQuantity)));
    }

    [Theory]
    [InlineData("Bitcoin")]
    [InlineData("")]
    public void CheckoutRequest_InvalidPaymentMethod_IsInvalid(string method)
    {
        var request = new CheckoutRequestDto
        {
            ShippingFullName = "Customer",
            PhoneNumber = "9876543210",
            AddressLine1 = "Address",
            City = "City",
            State = "State",
            PostalCode = "123456",
            Country = "India",
            PaymentMethod = method
        };

        var errors = Validate(request);

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(CheckoutRequestDto.PaymentMethod)));
    }

    [Fact]
    public void StockAdjustmentRequest_InvalidMovementType_IsInvalid()
    {
        var request = new StockAdjustmentRequestDto { ProductId = 1, QuantityChanged = 1, MovementType = "Unknown" };

        var errors = Validate(request);

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(StockAdjustmentRequestDto.MovementType)));
    }

    [Fact]
    public void ProductSearchRequest_PageSizeAboveMaximum_IsInvalid()
    {
        var errors = Validate(new ProductSearchRequestDto { PageNumber = 1, PageSize = 101 });

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(ProductSearchRequestDto.PageSize)));
    }

    private static List<ValidationResult> Validate(object instance)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(instance, new ValidationContext(instance), results, validateAllProperties: true);
        return results;
    }
}
