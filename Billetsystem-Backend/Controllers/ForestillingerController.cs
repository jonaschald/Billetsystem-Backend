using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Billetsystem_Backend.Controllers;

// Controller til at håndtere HTTP-forespørgsler om
// hentning og oprettelse af forestillinger
[ApiController]
[Route("api/[controller]")]
public class ForestillingerController : ControllerBase
{
    private readonly IForestillingService _forestillingService;

    public ForestillingerController(IForestillingService forestillingService)
    {
        _forestillingService = forestillingService;
    }

    // Håndterer Get-forespørgsel om offentlige forestillinger
    // til forestillingsoversigten (kundeside 1)
    [HttpGet]
    public async Task<ActionResult<List<ForestillingDto>>> HentForestillinger()
    {
        var forestillinger = await _forestillingService.HentForestillingerAsync();
        return Ok(forestillinger);
    }

    // Håndterer Get-forespørgsel om offentlige og inviterede
    // forestillinger til billetkontrollørens forestillingsoversigt
    [HttpGet("alle")]
    public async Task<ActionResult<List<ForestillingDto>>> HentAlleForestillinger()
    {
        var forestillinger = await _forestillingService.HentAlleForestillingerAsync();
        return Ok(forestillinger);
    }

    // Håndterer Get-forespørgsel om detaljer og tilhørende opførelser
    // til forestillingens detaljeside (kundeside 2)
    [HttpGet("{id}")]
    public async Task<ActionResult<ForestillingDetaljeDto>> HentDetaljer(int id)
    {
        var forestilling = await _forestillingService.HentDetaljerAsync(id);

        if (forestilling == null)
        {
            return NotFound();
        }

        return Ok(forestilling);
    }

    // Håndterer Get-forespørgsel om pladser i den valgte teatersal
    // til pladskortet på Opret forestilling (administratorside 1)
    [HttpGet("teatersal/{teatersalId}/pladser")]
    public async Task<ActionResult<List<PladsDto>>> HentPladser(int teatersalId)
    {
        var pladser = await _forestillingService.HentPladserAsync(teatersalId);
        return Ok(pladser);
    }

    // Håndterer Post-forespørgsel om oprettelse af en ny forestilling
    // fra Opret forestilling (administratorside 1)
    [HttpPost]
    public async Task<ActionResult<int>> OpretForestilling(OpretForestillingDto dto)
    {
        try
        {
            var forestillingId = await _forestillingService.OpretForestillingAsync(dto);
            return StatusCode(201, forestillingId);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}