using Billetsystem_Backend.DTOs;

namespace Billetsystem_Backend.Services;

// Interface til at definere, hvilke metoder OpfoerelseService skal implementere
public interface IOpfoerelseService
{
    Task<List<OpfoerelseOversigtDto>> HentOpfoerelserAsync();
    Task<int> OpretOpfoerelseAsync(OpretOpfoerelseDto dto);
    Task<List<ForestillingDto>> HentAlleForestillingerAsync();
}