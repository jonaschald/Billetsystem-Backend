namespace Billetsystem_Backend.Models;

public class Billet
{
    public int Id { get; set; }
    public required Bestilling Bestilling { get; set; }
    public int OpfoerelseId { get; set; }
    public required Opfoerelse Opfoerelse { get; set; }
    public required BilletType BilletType { get; set; }
    public int PladsId { get; set; }
    public Plads Plads { get; set; }
    public int Pris { get; set; }
}