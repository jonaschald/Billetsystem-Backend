using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Models;
using Billetsystem_Backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Controllers;

// Controller til at håndtere HTTP-forespørgsler om oprettelse
// af bestillinger på opsummeringssiden (kundeside 4)
[ApiController]
[Route("api/[controller]")]
public class BestillingerController : ControllerBase
{
    private readonly IBestillingService _bestillingService;

    public BestillingerController(IBestillingService bestillingService)
    {
        _bestillingService = bestillingService;
    }

    // Håndterer Post-forespørgsel om oprettelse af en ny bestilling
    [HttpPost]
    public async Task<ActionResult<BestillingDto>> OpretBestilling(OpretBestillingDto dto)
    {
        try
        {
            var bestilling = await _bestillingService.OpretBestillingAsync(dto);
            return StatusCode(201, TilBestillingDto(bestilling));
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
            Console.WriteLine(ex.ToString());

            return Conflict(ex.InnerException?.Message ?? ex.Message);
        }
    }

    // Omdanner bestillingen fra en model til en DTO,
    // så de relevante oplysninger kan returneres til frontenden
    private static BestillingDto TilBestillingDto(Bestilling bestilling)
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