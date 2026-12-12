namespace Billetsystem_Backend.DTOs;

// DTO til at definere, hvilke oplysninger om pladser der overføres fra backenden
// til pladskortet på billetbestillingssiden (kundeside 3) og Opret forestilling (administratorside 1)
public class PladsDto
{
    public int Id { get; set; }
    public string Raekke { get; set; }
    public int PladsNummer { get; set; }
    public string Omraade { get; set; }
    public bool BegraensetUdsigt {get; set;}
    public int PriskategoriId { get; set; }
    public string Kategori { get; set; }
    public int Pris { get; set; }
    public string Farve { get; set; }
    public bool ErSolgt { get; set; }
}