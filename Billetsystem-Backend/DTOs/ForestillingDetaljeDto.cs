namespace Billetsystem_Backend.DTOs;

public class ForestillingDetaljeDto
{
    public int Id { get; set; }
    public string Titel { get; set; } = string.Empty;
    public string Beskrivelse { get; set; } = string.Empty;
    public string BilledeUrl { get; set; } = string.Empty;

    public List<OpfoerelseDto> Opfoerelser { get; set; } = new();
}