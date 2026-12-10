using Billetsystem_Backend.Models;

namespace Billetsystem_Backend.DTOs;

public class OpretForestillingDto
{
    public string Titel { get; set; } = string.Empty;
    public int TeatersalId { get; set; }
    public string KortBeskrovelse { get; set; } = string.Empty;
    public string Beskrivelse { get; set; }
    public SalgsType SalgsType { get; set; }
    public string BilledUrl {get; set;} = string.Empty;
}