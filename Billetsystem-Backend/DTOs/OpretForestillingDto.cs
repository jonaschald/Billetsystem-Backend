using Billetsystem_Backend.Models;

namespace Billetsystem_Backend.DTOs;

public class OpretForestillingDto
{
    public string Titel { get; set; } = string.Empty;
    public int TeatersalId { get; set; }
    public string KortBeskrivelse { get; set; } = string.Empty;
    public string Beskrivelse { get; set; }
    public SalgsType SalgsType { get; set; }
    public string BilledeUrl {get; set;} = string.Empty;
}