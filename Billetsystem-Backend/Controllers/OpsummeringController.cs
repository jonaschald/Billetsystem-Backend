using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Billetsystem_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OpsummeringController : ControllerBase
{
    private IOpsummeringService _opsummeringService;

    public OpsummeringController(
        IOpsummeringService opsummeringService)
    {
        _opsummeringService = opsummeringService;
    }

    // Henter forestillingsinformation til opsummeringssiden
    [HttpGet("{id}")]
    public async Task<ActionResult<OpsummeringDto>> GetOpsummering(int id)
    {
        var opsummering = await _opsummeringService
            .GetOpsummeringAsync(id);

        if (opsummering == null)
        {
            return NotFound();
        }

        return Ok(opsummering);
    }
}