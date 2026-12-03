namespace Billetsystem_Backend.DTOs;

public class BestillingDto
{
    public int Id { get; set; }
    public int OpfoerelseId { get; set; }
    public DateTime BestillingDato { get; set; }
    public int TotalPris { get; set; }
}