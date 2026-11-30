using Billetsystem_Backend.Models;

namespace Billetsystem_Backend.Services;

public interface ITokenService
{
    string Create(Bruger bruger);
}