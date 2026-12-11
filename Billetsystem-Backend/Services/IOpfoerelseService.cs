using Billetsystem_Backend.DTOs;

namespace Billetsystem_Backend.Services;

public interface IOpfoerelseService
{
    Task<List<OpfoerelseOversigtDto>> HentOpfoerelserAsync();
    Task<int> OpretOpfoerelseAsync(OpretOpfoerelseDto dto);
    Task<List<ForestillingDto>> HentAlleForestillingerAsync();
}