namespace Billetsystem_Backend.DTOs;

public class ForestillingDto
{
    public int ForestillingId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string KortBeskrivelse { get; set; } = string.Empty;
    public string BilledeUrl { get; set; } = string.Empty;
}