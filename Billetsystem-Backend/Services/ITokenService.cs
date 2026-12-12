using Billetsystem_Backend.Models;

namespace Billetsystem_Backend.Services;

// Interface til at definere, hvilke metoder TokenService skal implementere
public interface ITokenService
{
    string OpretToken(Bruger bruger);
}