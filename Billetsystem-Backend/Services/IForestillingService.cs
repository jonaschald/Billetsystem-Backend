using Billetsystem_Backend.DTOs;

namespace Billetsystem_Backend.Services;

// Interface til at definere, hvilke metoder ForestillingService skal implementere
public interface IForestillingService
{
    Task<List<ForestillingDto>> HentForestillingerAsync();
    Task<List<ForestillingDto>> HentAlleForestillingerAsync();
    Task<ForestillingDetaljeDto?> HentDetaljerAsync(int id);
    Task<List<PladsDto>> HentPladserAsync(int teatersalId);
    Task<int> OpretForestillingAsync(OpretForestillingDto dto);
}