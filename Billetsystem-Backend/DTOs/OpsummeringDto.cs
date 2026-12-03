namespace Billetsystem_Backend.DTOs;

public class OpsummeringDto
{
    public int OpfoerelseId { get; set; }
    public string Titel { get; set; }
    public DateOnly Dato { get; set; }
    public string Tid { get; set; }
    public string Teatersal { get; set; }
}