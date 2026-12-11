using Billetsystem_Backend.DTOs;

namespace Billetsystem_Backend.Services;

public interface IForestillingService
{
    Task<List<ForestillingDto>> GetForestillingerAsync();
    Task<List<ForestillingDto>> GetAlleForestillingerAsync();
    Task<ForestillingDetaljeDto?> GetDetaljerAsync(int id);
    Task<List<PladsDto>> GetPladserAsync(int teatersalId);
    Task<int> OpretForestillingAsync(OpretForestillingDto dto);
}