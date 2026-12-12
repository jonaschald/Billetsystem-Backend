namespace Billetsystem_Backend.Models;

// Model til at definere, hvordan en kunde gemmes i databasen
// Beskriver en kunde og kundens kontaktoplysninger
public class Kunde
{
    public int Id { get; set; }
    public string Navn { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefon { get; set; }
}