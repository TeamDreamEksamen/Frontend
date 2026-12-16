namespace FitLifeFrontend.Models;

public class MedlemskabDto
{
    public string Id { get; set; } = "";
    public string MedlemId { get; set; } = "";
    public string Navn { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string Medlemskabstype { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime? OprettetDato { get; set; }
}