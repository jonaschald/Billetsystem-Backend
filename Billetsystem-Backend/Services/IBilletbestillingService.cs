using Billetsystem_Backend.DTOs;

namespace Billetsystem_Backend.Services;

public interface IBilletbestillingService
{
    Task<BilletbestillingDto?> GetBilletbestillingAsync(int id);
}