using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Models;
using Billetsystem_Backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BestillingerController : ControllerBase
{
    private readonly IBestillingService _bestillingService;

    public BestillingerController(IBestillingService bestillingService)
    {
        _bestillingService = bestillingService;
    }

    // Opretter en ny bestilling
    [HttpPost]
    public async Task<ActionResult<BestillingDto>> OpretBestilling(OpretBestillingDto dto)
    {
        try
        {
            var bestilling = await _bestillingService.OpretBestillingAsync(dto);
            return StatusCode(201, ToBestillingDTO(bestilling));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
        catch (DbUpdateException ex)
        {
            //return Conflict("Bestillingen kunne ikke gemmes.");
            Console.WriteLine(ex.ToString());

            return Conflict(ex.InnerException?.Message ?? ex.Message);
        }
    }

    // Omdanner Bestilling til BestillingDTO
    private static BestillingDto ToBestillingDTO(Bestilling bestilling)
    {
        return new BestillingDto()
        {
            Id = bestilling.Id,
            OpfoerelseId = bestilling.Opfoerelse.Id,
            BestillingDato = bestilling.BestillingDato,
            TotalPris = bestilling.TotalPris
        };
    }
}