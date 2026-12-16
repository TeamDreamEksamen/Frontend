namespace FitLifeFrontend.Models;

public class TraeningsLogDto
{
    public string Id { get; set; } = "";
    public string Oevelse { get; set; } = "";
    public double Vaegt { get; set; }
    public int Gentagelser { get; set; }
    public int Saet { get; set; }
    public DateTime Dato { get; set; }
}

public class OpretTraeningsLogDto
{
    public string Oevelse { get; set; } = "";
    public double Vaegt { get; set; }
    public int Gentagelser { get; set; }
    public int Saet { get; set; }
    public DateTime Dato { get; set; } = DateTime.Today;
}