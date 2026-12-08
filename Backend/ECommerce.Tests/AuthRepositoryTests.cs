
using ECommerce.Api.Data;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerce.Tests;

public class AuthRepositoryTests
{
    private static ECommerceDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ECommerceDbContext(options);
    }

    [Fact]
    public async Task GetByEmailAsync_ReturnsUser_WhenEmailExists()
    {
        using var context = CreateDbContext();

        var user = new User
        {
            FullName = "Test User",
            Email = "test@gmail.com",
            PasswordHash = "hashedpassword",
            Role = "Customer"
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var repository = new AuthRepository(context);

        var result = await repository.GetByEmailAsync("test@gmail.com");

        Assert.NotNull(result);
        Assert.Equal("Test User", result.FullName);
        Assert.Equal("test@gmail.com", result.Email);
    }

    [Fact]
    public async Task GetByEmailAsync_ReturnsNull_WhenEmailDoesNotExist()
    {
        using var context = CreateDbContext();

        var repository = new AuthRepository(context);

        var result = await repository.GetByEmailAsync("unknown@gmail.com");

        Assert.Null(result);
    }

    [Fact]
    public async Task EmailExistsAsync_ReturnsTrue_WhenEmailExists()
    {
        using var context = CreateDbContext();

        context.Users.Add(new User
        {
            FullName = "Test User",
            Email = "test@gmail.com",
            PasswordHash = "hashedpassword",
            Role = "Customer"
        });

        await context.SaveChangesAsync();

        var repository = new AuthRepository(context);

        var result = await repository.EmailExistsAsync("test@gmail.com");

        Assert.True(result);
    }

    [Fact]
    public async Task EmailExistsAsync_ReturnsFalse_WhenEmailDoesNotExist()
    {
        using var context = CreateDbContext();

        var repository = new AuthRepository(context);

        var result = await repository.EmailExistsAsync("unknown@gmail.com");

        Assert.False(result);
    }

    [Fact]
    public async Task AddAsync_SavesUserToDatabase()
    {
        using var context = CreateDbContext();

        var repository = new AuthRepository(context);

        var user = new User
        {
            FullName = "New User",
            Email = "newuser@gmail.com",
            PasswordHash = "hashedpassword",
            Role = "Customer"
        };

        await repository.AddAsync(user);

        var savedUser = await context.Users
            .FirstOrDefaultAsync(u => u.Email == "newuser@gmail.com");

        Assert.NotNull(savedUser);
        Assert.Equal("New User", savedUser.FullName);
        Assert.Equal("Customer", savedUser.Role);
    }
}
