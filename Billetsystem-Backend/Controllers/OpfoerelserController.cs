using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Billetsystem_Backend.Controllers;

// Controller til at håndtere HTTP-forespørgsler om hentning
// og oprettelse af opførelser på Opret opførelser (administratorside 2)
[ApiController]
[Route("api/[controller]")]
public class OpfoerelserController : ControllerBase
{
    private readonly IOpfoerelseService _opfoerelseService;

    public OpfoerelserController(IOpfoerelseService opfoerelseService)
    {
        _opfoerelseService = opfoerelseService;
    }

    // Håndterer Get-forespørgsel om alle forestillinger
    // til dropdown-meny på Opret opførelser
    [HttpGet("forestillinger")]
    public async Task<ActionResult<List<ForestillingDto>>> HentForestillinger()
    {
        var forestillinger = await _opfoerelseService.HentAlleForestillingerAsync();
        return Ok(forestillinger);
    }

    // Håndterer Get-forespørgsel om alle opførelser
    // til opførelsesoversigten på Opret opførelser
    [HttpGet]
    public async Task<ActionResult<List<OpfoerelseOversigtDto>>> HentOpfoerelser()
    {
        var opfoerelser = await _opfoerelseService.HentOpfoerelserAsync();
        return Ok(opfoerelser);
    }

    // Håndterer Post-forespørgsel om oprettelse af en ny opførelse
    [HttpPost]
    public async Task<ActionResult<int>> OpretOpfoerelse(OpretOpfoerelseDto dto)
    {
        try {
            var opfoerelseId = await _opfoerelseService.OpretOpfoerelseAsync(dto);
            return StatusCode(201, opfoerelseId);
        }
        catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        }
    }
}