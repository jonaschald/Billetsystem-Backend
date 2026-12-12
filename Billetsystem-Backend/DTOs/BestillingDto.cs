namespace Billetsystem_Backend.DTOs;

// DTO til at definere, hvilke oplysninger om en gennemført bestilling
// der overføres fra backenden til opsummeringssiden (kundeside 4)
public class BestillingDto
{
    public int Id { get; set; }
    public int OpfoerelseId { get; set; }
    public DateTime BestillingDato { get; set; }
    public int TotalPris { get; set; }
}