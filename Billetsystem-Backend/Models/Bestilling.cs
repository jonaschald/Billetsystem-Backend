namespace Billetsystem_Backend.Models;

// Model til at definere, hvordan en bestilling gemmes i databasen
// Beskriver en kundes bestilling til en opførelse
public class Bestilling
{
    public int Id { get; set; }
    public required Kunde Kunde { get; set; }
    public required Opfoerelse Opfoerelse { get; set; }
    public DateTime BestillingDato { get; set; }
    public BestillingStatus BestillingStatus { get; set; }
    public int TotalPris { get; set; }
}

// Definerer de mulige tilstande for en bestilling
public enum BestillingStatus
{
    IkkeBestilt,
    Bestilt
}