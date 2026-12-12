namespace Billetsystem_Backend.Models;

// Model til at definere, hvordan en bruger rolle gemmes i databasen
// Beskriver en bruger rolle f.eks. administrator eller billetkontrollør
public class Rolle
{
    public int Id { get; set; }
    public string Navn { get; set; } = string.Empty;
}