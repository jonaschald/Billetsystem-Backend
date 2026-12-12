namespace Billetsystem_Backend.Models;

// Model til at definere, hvordan en plads gemmes i databasen
// Beskriver en plads i en teatersal og dens priskategori
public class Plads
{
    public int Id { get; set; }
    public required Teatersal? Teatersal { get; set; }
    public int TeatersalId { get; set; }
    public string Raekke { get; set; } = string.Empty;
    public int PladsNummer { get; set; }
    public string Omraade { get; set; } = string.Empty;
    public required Priskategori? Priskategori { get; set; }
    public int PriskategoriId { get; set; }
    public bool BegraensetUdsigt { get; set; }
}