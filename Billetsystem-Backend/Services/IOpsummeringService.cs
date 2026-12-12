using Billetsystem_Backend.DTOs;

namespace Billetsystem_Backend.Services;

// Interface til at definere, hvilke metoder OpsummeringService skal implementere
public interface IOpsummeringService
{
    Task<OpsummeringDto?> HentOpsummeringAsync(int id);
}