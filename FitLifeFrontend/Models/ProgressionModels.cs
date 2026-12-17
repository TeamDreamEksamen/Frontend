using System.Text.Json.Serialization;
namespace FitLifeFrontend.Models;

public class TraeningsLogDto
{
    public string Id { get; set; } = "";
    
    [JsonPropertyName("Øvelse")]
    public string Oevelse { get; set; } = "";
    
    [JsonPropertyName("Vægt")]
    public double Vaegt { get; set; }
    public int Gentagelser { get; set; }
    
    [JsonPropertyName("Sæt")]
    public int Saet { get; set; }
    public DateTime Dato { get; set; }
}

public class OpretTraeningsLogDto
{
    [JsonPropertyName("Øvelse")]
    public string Oevelse { get; set; } = "";
    
    [JsonPropertyName("Vægt")]
    public double Vaegt { get; set; }
    public int Gentagelser { get; set; }
    
    [JsonPropertyName("Sæt")]
    public int Saet { get; set; }
    public DateTime Dato { get; set; } = DateTime.Today;
}