using Billetsystem_Backend.DTOs;

namespace Billetsystem_Backend.Services;

public interface IOpsummeringService
{
    Task<OpsummeringDto?> GetOpsummeringAsync(int id);
}