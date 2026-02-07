// Controllers/UserController.cs
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    // Using CUSTOM Authorize Attribute
    [HttpGet("profile")]
    [Authorize] // Any authenticated user
    public IActionResult GetProfile()
    {
        var user = (User)HttpContext.Items["User"];
        return Ok(new { user.Id, user.Email, user.Name, user.Role });
    }

    [HttpGet("admin")]
    [Authorize("Admin")] // Only Admin role
    public IActionResult AdminOnly()
    {
        return Ok(new { message = "Admin access granted" });
    }

    // Using BUILT-IN [Authorize] Attribute
    [HttpGet("dashboard")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public IActionResult Dashboard()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        
        return Ok(new { userId, email, role });
    }

    [HttpGet("admin-panel")]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public IActionResult AdminPanel()
    {
        return Ok(new { message = "Admin panel access" });
    }
}