namespace Billetsystem_Backend.DTOs;

public class OpfoerelseOversigtDto
{
    public int Id { get; set; }
    public int ForestillingId { get; set; }
    public string ForestillingTitel { get; set; } = string.Empty;
    public DateOnly Dato { get; set; }
    public string Tid { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}