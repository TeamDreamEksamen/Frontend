using System.Text.Json.Serialization;
namespace FitLifeFrontend.Models;

public class HoldDto
{
    [JsonPropertyName("holdId")]
    public string Id { get; set; } = "";
    
    [JsonPropertyName("holdNavn")]
    public string Navn { get; set; } = "";
    
    public string Beskrivelse { get; set; } = "";
    public string Instruktor { get; set; } = "";
    public DateTime StartTid { get; set; }
    public DateTime SlutTid { get; set; }
    public int Kapacitet { get; set; }
    public int AntalTilmeldte { get; set; }
    public string Status { get; set; } = "";
}

public class BookingRequest
{
    public string HoldId { get; set; } = "";
}