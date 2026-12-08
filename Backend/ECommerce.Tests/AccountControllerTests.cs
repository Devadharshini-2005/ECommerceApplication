using System.Security.Claims;
using ECommerce.Api.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace ECommerce.Tests;

public class AccountControllerTests
{
    [Fact]
    public void GetProfile_ReturnsClaimsInResponse()
    {
        var controller = CreateController(
            new Claim(ClaimTypes.NameIdentifier, "42"),
            new Claim(ClaimTypes.Name, "Test User"),
            new Claim(ClaimTypes.Email, "test@example.com"),
            new Claim(ClaimTypes.Role, "Customer"));

        var result = controller.GetProfile();

        var ok = Assert.IsType<OkObjectResult>(result);
        var value = ok.Value!;
        Assert.Equal("42", GetProperty(value, "UserId"));
        Assert.Equal("Test User", GetProperty(value, "FullName"));
        Assert.Equal("test@example.com", GetProperty(value, "Email"));
        Assert.Equal("Customer", GetProperty(value, "Role"));
    }

    [Fact]
    public void GetProfile_ReturnsNullValues_WhenClaimsAreMissing()
    {
        var controller = CreateController();

        var result = controller.GetProfile();

        var value = Assert.IsType<OkObjectResult>(result).Value!;
        Assert.Null(GetProperty(value, "UserId"));
        Assert.Null(GetProperty(value, "FullName"));
        Assert.Null(GetProperty(value, "Email"));
        Assert.Null(GetProperty(value, "Role"));
    }

    [Fact]
    public void CustomerDashboard_ReturnsCustomerMessage()
    {
        var result = new AccountController().CustomerDashboard();

        var value = Assert.IsType<OkObjectResult>(result).Value!;
        Assert.Equal("Welcome to Customer Portal!", GetProperty(value, "Message"));
    }

    [Fact]
    public void AdminDashboard_ReturnsAdminMessage()
    {
        var result = new AccountController().AdminDashboard();

        var value = Assert.IsType<OkObjectResult>(result).Value!;
        Assert.Equal("Welcome to Admin Portal!", GetProperty(value, "Message"));
    }

    [Fact]
    public void AccountEndpoints_HaveExpectedAuthorizationAttributes()
    {
        var type = typeof(AccountController);
        var profile = type.GetMethod(nameof(AccountController.GetProfile))!;
        var customer = type.GetMethod(nameof(AccountController.CustomerDashboard))!;
        var admin = type.GetMethod(nameof(AccountController.AdminDashboard))!;

        Assert.NotNull(profile.GetCustomAttributes(typeof(AuthorizeAttribute), true).Single());
        Assert.Equal("Customer", ((AuthorizeAttribute)Assert.Single(customer.GetCustomAttributes(typeof(AuthorizeAttribute), true))).Roles);
        Assert.Equal("Admin", ((AuthorizeAttribute)Assert.Single(admin.GetCustomAttributes(typeof(AuthorizeAttribute), true))).Roles);
    }

    private static AccountController CreateController(params Claim[] claims)
    {
        var controller = new AccountController
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"))
                }
            }
        };
        return controller;
    }

    private static object? GetProperty(object value, string name) => value.GetType().GetProperty(name)!.GetValue(value);
}
