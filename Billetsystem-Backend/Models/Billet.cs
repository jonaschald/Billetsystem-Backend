using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Models;

// Model til at definere, hvordan en billet gemmes i databasen
// Beskriver en billet med tilhørende bestilling, opførelse, billettype og plads
// Kombinationen af OpfoerelseId og PladsId skal være unik for at undgå dobbeltbooking
[Index(nameof(OpfoerelseId), nameof(PladsId), IsUnique = true)]
public class Billet
{
    public int Id { get; set; }
    public int BestillingId { get; set; }
    public required Bestilling Bestilling { get; set; }
    public int OpfoerelseId { get; set; }
    public required Opfoerelse Opfoerelse { get; set; }
    public required BilletType BilletType { get; set; }
    public int PladsId { get; set; }
    public required Plads Plads { get; set; }
    public int Pris { get; set; }
}