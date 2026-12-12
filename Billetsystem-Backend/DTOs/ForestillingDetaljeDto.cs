namespace Billetsystem_Backend.DTOs;

// DTO til at definere, hvilke oplysninger om en forestillings detaljer og tilhørende opførelser
// der overføres fra backenden til forestillingens detaljeside (kundeside 2)
public class ForestillingDetaljeDto
{
    public int Id { get; set; }
    public string Titel { get; set; } = string.Empty;
    public string Beskrivelse { get; set; } = string.Empty;
    public string BilledeUrl { get; set; } = string.Empty;
    public List<OpfoerelseDto> Opfoerelser { get; set; } = new();
}