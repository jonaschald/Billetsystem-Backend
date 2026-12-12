using Billetsystem_Backend.Models;
namespace Billetsystem_Backend.DTOs;

// DTO til at definere, hvilke oplysninger der overføres fra
// Opret forestilling (administratorside 1) til backenden ved oprettelse af en forestilling
public class OpretForestillingDto
{
    public string Titel { get; set; } = string.Empty;
    public int TeatersalId { get; set; }
    public string KortBeskrivelse { get; set; } = string.Empty;
    public string Beskrivelse { get; set; }
    public SalgsType SalgsType { get; set; }
    public string BilledeUrl {get; set;} = string.Empty;
}