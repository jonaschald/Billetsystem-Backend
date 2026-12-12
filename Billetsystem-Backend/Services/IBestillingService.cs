using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Models;

namespace Billetsystem_Backend.Services;

// Interface til at definere, hvilke metoder BestillingService skal implementere
public interface IBestillingService
{
    Task<Bestilling> OpretBestillingAsync(OpretBestillingDto dto);
}