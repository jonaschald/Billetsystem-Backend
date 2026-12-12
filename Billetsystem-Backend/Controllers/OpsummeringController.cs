using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Billetsystem_Backend.Controllers;

// Controller til at håndtere HTTP-forespørgsler om oplysninger
// til opsummeringssiden (kundeside 4) og ordrebekræftelsessiden (kundeside 5)
[ApiController]
[Route("api/[controller]")]
public class OpsummeringController : ControllerBase
{
    private readonly IOpsummeringService _opsummeringService;

    public OpsummeringController(IOpsummeringService opsummeringService)
    {
        _opsummeringService = opsummeringService;
    }

    // Håndterer Get-forespørgsel om oplysninger om den valgte opførelse
    [HttpGet("{id}")]
    public async Task<ActionResult<OpsummeringDto>> HentOpsummering(int id)
    {
        var opsummering = await _opsummeringService
            .HentOpsummeringAsync(id);

        if (opsummering == null)
        {
            return NotFound();
        }

        return Ok(opsummering);
    }
}