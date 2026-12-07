using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Models;

// Undgår dobbelt bookinger
// Kombinationen af OpførelsesId og PladsId skal være unik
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