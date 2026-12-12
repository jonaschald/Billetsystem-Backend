namespace Billetsystem_Backend.DTOs;

// DTO til at definere, hvilke oplysninger om en opførelse og dens pladser
// der overføres fra backenden til billetbestillingssiden (kundeside 3)
public class BilletbestillingDto
{
    public int OpfoerelseId { get; set; }
    public int ForestillingId { get; set; }
    public string Titel { get; set; }
    public DateOnly Dato { get; set; }
    public string Tid { get; set; }
    public int TeatersalId { get; set; }
    public string Teatersal { get; set; }
    public int Kapacitet { get; set; }
    public int AntalLedigePladser { get; set; }
    public List<PladsDto> Pladser { get; set; } = new();
}