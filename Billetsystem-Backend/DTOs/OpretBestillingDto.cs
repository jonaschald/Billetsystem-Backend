using System.ComponentModel.DataAnnotations;

namespace Billetsystem_Backend.DTOs;

public class OpretBestillingDto
{
    [Required]
    public int OpfoerelseId { get; set; }
    
    [Required]
    public string KundeNavn { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string KundeEmail { get; set; } = string.Empty;
    
    public string? KundeTelefon { get; set; }
    public int VoksenBilletter { get; set; }
    public int BoerneBilletter { get; set; }
    
    [Required]
    public List<int> PladsIds { get; set; } = new();
}