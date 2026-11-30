namespace Billetsystem_Backend.DTOs;

public class ForestillingDto
{
    public int Id { get; set; }
    public string Titel { get; set; } = string.Empty;
    public string KortBeskrivelse { get; set; } = string.Empty;
    public string BilledeUrl { get; set; } = string.Empty;
}