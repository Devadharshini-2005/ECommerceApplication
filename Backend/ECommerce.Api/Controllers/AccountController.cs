
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AccountController : ControllerBase
{
    // Accessible only to logged-in users
    [HttpGet("profile")]
    [Authorize]
    public IActionResult GetProfile()
    {
        return Ok(new
        {
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            FullName = User.FindFirstValue(ClaimTypes.Name),
            Email = User.FindFirstValue(ClaimTypes.Email),
            Role = User.FindFirstValue(ClaimTypes.Role)
        });
    }

    // Accessible only to Customers
    [HttpGet("customer")]
    [Authorize(Roles = "Customer")]
    public IActionResult CustomerDashboard()
    {
        return Ok(new
        {
            Message = "Welcome to Customer Portal!"
        });
    }

    // Accessible only to Admins
    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public IActionResult AdminDashboard()
    {
        return Ok(new
        {
            Message = "Welcome to Admin Portal!"
        });
    }
}
