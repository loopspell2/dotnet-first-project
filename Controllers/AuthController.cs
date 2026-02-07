// Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using BCrypt.Net;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IJwtService _jwtService;
    private readonly ApplicationDbContext _context; // Your DbContext

    public AuthController(IJwtService jwtService, ApplicationDbContext context)
    {
        _jwtService = jwtService;
        _context = context;
    }

    // POST: api/auth/signup
    [HttpPost("signup")]
    public async Task<IActionResult> Signup([FromBody] SignupRequest request)
    {
        // Check if user exists
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email);
        
        if (existingUser != null)
        {
            return BadRequest(new { message = "User already exists" });
        }

        // Hash password
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

        // Create user
        var user = new User
        {
            Email = request.Email,
            Password = hashedPassword,
            Name = request.Name,
            Role = request.Role ?? "User"
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Generate JWT
        var token = _jwtService.GenerateToken(user);

        var response = new AuthResponse
        {
            Token = token,
            User = new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                Name = user.Name,
                Role = user.Role
            }
        };

        return Ok(response);
    }

    // POST: api/auth/signin
    [HttpPost("signin")]
    public async Task<IActionResult> Signin([FromBody] SigninRequest request)
    {
        // Find user
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null)
        {
            return Unauthorized(new { message = "Invalid credentials" });
        }

        // Verify password
        bool isValidPassword = BCrypt.Net.BCrypt.Verify(
            request.Password, 
            user.Password
        );

        if (!isValidPassword)
        {
            return Unauthorized(new { message = "Invalid credentials" });
        }

        // Generate JWT
        var token = _jwtService.GenerateToken(user);

        var response = new AuthResponse
        {
            Token = token,
            User = new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                Name = user.Name,
                Role = user.Role
            }
        };

        return Ok(response);
    }
}