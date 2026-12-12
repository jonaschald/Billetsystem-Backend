namespace Billetsystem_Backend.DTOs;

// DTO til at definere, hvilke oplysninger om opførelser der overføres
// fra backenden til opførelsesoversigten på Opret opførelser (administratorside 2)
public class OpfoerelseOversigtDto
{
    public int Id { get; set; }
    public int ForestillingId { get; set; }
    public string ForestillingTitel { get; set; } = string.Empty;
    public DateOnly Dato { get; set; }
    public string Tid { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}