namespace Billetsystem_Backend.DTOs;

// DTO til at definere, hvilke oplysninger om forestillinger der overføres fra backenden
// til forestillingsoversigten (kundeside 1 og billetkontrollørsiden) samt Opret opførelser (administratorside 2)
public class ForestillingDto
{
    public int Id { get; set; }
    public string Titel { get; set; } = string.Empty;
    public string KortBeskrivelse { get; set; } = string.Empty;
    public string BilledeUrl { get; set; } = string.Empty;
}