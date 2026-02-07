// Models/User.cs
public class User
{
    public int Id { get; set; }
    public string Email { get; set; }
    public string Password { get; set; } // Hashed
    public string Name { get; set; }
    public string Role { get; set; } // "Admin", "User", etc.
}

// DTOs/SignupRequest.cs
public class SignupRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string Name { get; set; }
    public string Role { get; set; } = "User";
}

// DTOs/SigninRequest.cs
public class SigninRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
}

// DTOs/AuthResponse.cs
public class AuthResponse
{
    public string Token { get; set; }
    public UserDto User { get; set; }
}

public class UserDto
{
    public int Id { get; set; }
    public string Email { get; set; }
    public string Name { get; set; }
    public string Role { get; set; }
}