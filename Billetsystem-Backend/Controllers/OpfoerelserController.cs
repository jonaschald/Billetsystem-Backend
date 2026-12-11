using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Billetsystem_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OpfoerelserController : ControllerBase
{
    private IOpfoerelseService _opfoerelseService;

    public OpfoerelserController(IOpfoerelseService opfoerelseService)
    {
        _opfoerelseService = opfoerelseService;
    }

    // Henter alle forestillinger til administratoren til admin dropdown-menu på opret forestilling siden
    [HttpGet("forestillinger")]
    public async Task<ActionResult<List<ForestillingDto>>> HentForestillinger()
    {
        var forestillinger = await _opfoerelseService.HentAlleForestillingerAsync();
        return Ok(forestillinger);
    }

    // Henter alle opførelser fra databasen til admin tabel på opret forestilling siden
    [HttpGet]
    public async Task<ActionResult<List<OpfoerelseOversigtDto>>> HentOpfoerelser()
    {
        var opfoerelser = await _opfoerelseService.HentOpfoerelserAsync();
        return Ok(opfoerelser);
    }

    // Modtager oplysninger om en ny opførelse fra adminsiden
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