namespace Billetsystem_Backend.DTOs;

public class BilletbestillingDto
{
    public int OpfoerelseId { get; set; }
    public int ForestillingId { get; set; }
    public string Titel { get; set; }
    public DateOnly Dato { get; set; }
    public string Tid  { get; set; }
    public int TeatersalId { get; set; }
    public string Teatersal { get; set; }
    public int Kapacitet { get; set; }
    public int AntalLedigePladser { get; set; }

    public List<PladsDto> Pladser { get; set; } = new();
}