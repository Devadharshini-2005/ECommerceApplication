using ECommerce.Api.DTOs.Inventory;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Implementations;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class InventoryServiceTests
{
    private readonly Mock<IInventoryRepository> repository = new();

    [Theory]
    [InlineData("StockIn", 5, 15)]
    [InlineData("StockOut", -5, 5)]
    [InlineData("Adjustment", -3, 7)]
    [InlineData("Adjustment", 3, 13)]
    public async Task AdjustStockAsync_UpdatesProductAndCreatesMovement(
        string movementType, int change, int expectedStock)
    {
        var product = new Product { ProductId = 1, ProductName = "Phone", StockQuantity = 10, IsActive = true };
        Inventory? savedMovement = null;
        repository.Setup(r => r.GetProductByIdAsync(1)).ReturnsAsync(product);
        repository.Setup(r => r.AddMovementAsync(It.IsAny<Inventory>()))
            .Callback<Inventory>(movement => savedMovement = movement)
            .Returns(Task.CompletedTask);
        var service = new InventoryService(repository.Object);

        var result = await service.AdjustStockAsync(new StockAdjustmentRequestDto
        {
            ProductId = 1,
            QuantityChanged = change,
            MovementType = movementType,
            Notes = "Test movement"
        });

        Assert.Equal(expectedStock, product.StockQuantity);
        Assert.NotNull(savedMovement);
        Assert.Equal(change, savedMovement.QuantityChanged);
        Assert.Equal(expectedStock, savedMovement.StockAfter);
        Assert.Equal(movementType, savedMovement.MovementType);
        Assert.Equal("Test movement", savedMovement.Notes);
        Assert.Equal("Phone", result.ProductName);
        Assert.Equal(expectedStock, result.StockAfter);
        repository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task AdjustStockAsync_Throws_WhenProductDoesNotExist()
    {
        repository.Setup(r => r.GetProductByIdAsync(99)).ReturnsAsync((Product?)null);
        var service = new InventoryService(repository.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.AdjustStockAsync(
            new StockAdjustmentRequestDto { ProductId = 99, QuantityChanged = 1, MovementType = "StockIn" }));

        Assert.Equal("Product not found.", exception.Message);
        repository.Verify(r => r.AddMovementAsync(It.IsAny<Inventory>()), Times.Never);
    }

    [Fact]
    public async Task AdjustStockAsync_Throws_WhenProductIsInactive()
    {
        repository.Setup(r => r.GetProductByIdAsync(1)).ReturnsAsync(new Product { ProductId = 1, IsActive = false });
        var service = new InventoryService(repository.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.AdjustStockAsync(
            new StockAdjustmentRequestDto { ProductId = 1, QuantityChanged = 1, MovementType = "StockIn" }));

        Assert.Equal("Product is inactive.", exception.Message);
    }

    [Theory]
    [InlineData(0, "Quantity change cannot be zero.")]
    [InlineData(-5, "StockIn quantity must be positive.")]
    public async Task AdjustStockAsync_Throws_WhenQuantityIsInvalid(int quantity, string message)
    {
        repository.Setup(r => r.GetProductByIdAsync(1)).ReturnsAsync(new Product { ProductId = 1, StockQuantity = 10, IsActive = true });
        var service = new InventoryService(repository.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.AdjustStockAsync(
            new StockAdjustmentRequestDto
            {
                ProductId = 1,
                QuantityChanged = quantity,
                MovementType = quantity == 0 ? "Adjustment" : "StockIn"
            }));

        Assert.Equal(message, exception.Message);
    }

    [Fact]
    public async Task AdjustStockAsync_Throws_WhenStockOutQuantityIsPositive()
    {
        repository.Setup(r => r.GetProductByIdAsync(1)).ReturnsAsync(new Product { ProductId = 1, StockQuantity = 10, IsActive = true });
        var service = new InventoryService(repository.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.AdjustStockAsync(
            new StockAdjustmentRequestDto { ProductId = 1, QuantityChanged = 1, MovementType = "StockOut" }));

        Assert.Equal("StockOut quantity must be negative.", exception.Message);
    }

    [Fact]
    public async Task AdjustStockAsync_Throws_WhenStockWouldBecomeNegative()
    {
        repository.Setup(r => r.GetProductByIdAsync(1)).ReturnsAsync(new Product { ProductId = 1, StockQuantity = 2, IsActive = true });
        var service = new InventoryService(repository.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.AdjustStockAsync(
            new StockAdjustmentRequestDto { ProductId = 1, QuantityChanged = -3, MovementType = "StockOut" }));

        Assert.Equal("Insufficient stock. Stock cannot become negative.", exception.Message);
        repository.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task GetAllMovementsAsync_MapsProductNames()
    {
        var movement = new Inventory { InventoryId = 2, ProductId = 1, QuantityChanged = 4, StockAfter = 9, MovementType = "StockIn", Product = new Product { ProductName = "Phone" } };
        repository.Setup(r => r.GetAllMovementsAsync()).ReturnsAsync(new List<Inventory> { movement });
        var service = new InventoryService(repository.Object);

        var result = await service.GetAllMovementsAsync();

        var mapped = Assert.Single(result);
        Assert.Equal(2, mapped.InventoryId);
        Assert.Equal("Phone", mapped.ProductName);
        Assert.Equal(4, mapped.QuantityChanged);
        Assert.Equal(9, mapped.StockAfter);
    }

    [Fact]
    public async Task GetMovementsByProductIdAsync_ForwardsProductIdAndMapsResults()
    {
        repository.Setup(r => r.GetMovementsByProductIdAsync(1)).ReturnsAsync(new List<Inventory>
        {
            new() { ProductId = 1, MovementType = "StockOut", QuantityChanged = -2, Product = new Product { ProductName = "Phone" } }
        });
        var service = new InventoryService(repository.Object);

        var result = await service.GetMovementsByProductIdAsync(1);

        Assert.Equal("Phone", Assert.Single(result).ProductName);
        repository.Verify(r => r.GetMovementsByProductIdAsync(1), Times.Once);
    }
}
