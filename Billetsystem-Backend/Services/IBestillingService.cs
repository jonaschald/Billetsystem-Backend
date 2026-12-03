using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Models;

namespace Billetsystem_Backend.Services;

public interface IBestillingService
{
    Task<Bestilling> OpretBestillingAsync(OpretBestillingDto dto);
}