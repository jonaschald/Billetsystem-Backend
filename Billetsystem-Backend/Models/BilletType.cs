namespace Billetsystem_Backend.Models;

// Model til at definere, hvordan en billettype gemmes i databasen
// Beskriver en billettype, eksempelvis voksen eller barn
public class BilletType
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Beskrivelse { get; set; } = string.Empty;
}