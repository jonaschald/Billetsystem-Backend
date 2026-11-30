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
}