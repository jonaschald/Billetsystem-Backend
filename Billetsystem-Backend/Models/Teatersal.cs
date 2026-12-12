namespace Billetsystem_Backend.Models;

// Model til at definere, hvordan en teatersal gemmes i databasen
// Beskriver en teatersal med navn og samlet kapacitet
public class Teatersal
{
    public int Id { get; set; }
    public string Navn { get; set; } = string.Empty;
    public int Kapacitet { get; set; }
}