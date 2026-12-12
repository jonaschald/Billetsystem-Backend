namespace Billetsystem_Backend.Models;

// Model til at definere, hvordan en priskategori gemmes i databasen
// Beskriver en priskategori med tilhørende pris og farve
public class Priskategori
{
    public int Id { get; set; }
    public string Kategori { get; set; } = string.Empty;
    public int Pris { get; set; } = 0;
    public string Farve { get; set; } = string.Empty;
}