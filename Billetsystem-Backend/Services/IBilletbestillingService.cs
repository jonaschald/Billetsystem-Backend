using Billetsystem_Backend.DTOs;

namespace Billetsystem_Backend.Services;

// Interface til at definere, hvilke metoder BilletbestillingService skal implementere
public interface IBilletbestillingService
{
    Task<BilletbestillingDto?> HentBilletbestillingAsync(int id);
}