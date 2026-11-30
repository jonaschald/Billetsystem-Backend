using Billetsystem_Backend.Data;
using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ForestillingerController : ControllerBase
{
    private BilletDbContext _context;

    public ForestillingerController(BilletDbContext context)
    {
        _context = context;
    }
    
    // Metode der henter en liste med forestillinger fra databasen og omdanner dem
    // til DTO'er, så de relevante oplysninger kan vises i oversigten i frontenden
    [HttpGet]
    public ActionResult<List<ForestillingDto>> Get()
    {
        var forestillinger = _context.Forestillinger
            .AsNoTracking()
            .ToList()
            .Select(ToForestillingDto)
            .ToList();
        
        return Ok(forestillinger);
    }
    
    // Metode der omdanner Forestilling (model) til ForestillingDto
    private static ForestillingDto ToForestillingDto(Forestilling fo) => new()
    {
        ForestillingId = fo.Id,
        Title = fo.Titel,
        KortBeskrivelse = fo.KortBeskrivelse,
        BilledeUrl = fo.BilledeUrl
    };
}