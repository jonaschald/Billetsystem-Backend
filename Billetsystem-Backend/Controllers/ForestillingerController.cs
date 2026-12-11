using Billetsystem_Backend.Data;
using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Models;
using Billetsystem_Backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ForestillingerController : ControllerBase
{
    private BilletDbContext _context;
    private IForestillingService _forestillingService;

    public ForestillingerController(IForestillingService forestillingService, BilletDbContext context)
    {
        _forestillingService = forestillingService;
        _context = context;
    }
    
    // Metode der henter en liste med offentlige forestillinger via vores ForestillingService, så de kan vises på forsiden
    [HttpGet]
    public async Task<ActionResult<List<ForestillingDto>>> GetForestillinger()
    {
        var forestillinger = await _forestillingService.GetForestillingerAsync();
        return Ok(forestillinger);
    }
    
    // Henter alle forestillinger til billetkontrollørens oversigt
    [HttpGet("alle")]
    public async Task<ActionResult<List<ForestillingDto>>> GetAlleForestillinger()
    {
        var forestillinger = await _forestillingService.GetAlleForestillingerAsync();
        return Ok(forestillinger);
    }
    
    // Metode der henter detaljer og tilhørende opførsler for den valgte forestilling
    [HttpGet("{id}")]
    public async Task<ActionResult<ForestillingDetaljeDto>> GetDetaljer(int id)
    {
        var forestilling = await _forestillingService.GetDetaljerAsync(id);
        if (forestilling == null) {
            return NotFound();
        }
        return Ok(forestilling);
    }
    
    // Henter pladserne i den valgte teatersal
    [HttpGet("teatersal/{teatersalId}/pladser")]
    public async Task<ActionResult<List<PladsDto>>> GetPladser(int teatersalId) 
    {
        var pladser = await _forestillingService.GetPladserAsync(teatersalId);
        return Ok(pladser);
    }
    
    
    // Modtager oplysninger om ny forestilling fra Admin siden og opretter forestillingen via. forestillingsService
    [HttpPost]
    public async Task<ActionResult<int>> Opretforestilling(OpretForestillingDto dto)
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