using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Models;

namespace Billetsystem_Backend.Services;

// Interface til at definere, hvilke metoder AuthService skal implementere
public interface IAuthService
{
    Task<Bruger?> LoginAsync(LoginDto loginDto);
}