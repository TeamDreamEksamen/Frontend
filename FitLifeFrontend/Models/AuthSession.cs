namespace FitLifeFrontend.Models;

public class AuthSession
{
    public string Token { get; set; } = "";
    public string ExpiresAt { get; set; } = "";
    public string FullName { get; set; } = "";
    public string MedlemId { get; set; } = "";
}