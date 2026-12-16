namespace FitLifeFrontend.Models;

public class LoginDto
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

public class RegisterDto
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

public class AuthResponseDto
{
    public string Token { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public string UserId { get; set; } = "";
    public Guid? MedlemId { get; set; }
    public string FullName { get; set; } = "";
    public List<string> Roles { get; set; } = new();
}