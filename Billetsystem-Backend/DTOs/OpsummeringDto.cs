namespace Billetsystem_Backend.DTOs;

// DTO til at definere, hvilke oplysninger om en opførelse der overføres
// fra backenden til opsummeringssiden (kundeside 4) og ordrebekræftelsessiden (kundeside 5)
public class OpsummeringDto
{
    public int OpfoerelseId { get; set; }
    public string Titel { get; set; }
    public DateOnly Dato { get; set; }
    public string Tid { get; set; }
    public string Teatersal { get; set; }
}