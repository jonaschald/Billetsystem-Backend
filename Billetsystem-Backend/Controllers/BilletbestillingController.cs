using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Billetsystem_Backend.Controllers;

// Controller til at håndtere HTTP-forespørgsler om oplysninger
// til billetbestillingssiden (kundeside 3)
[ApiController]
[Route("api/[controller]")]
public class BilletbestillingController : ControllerBase
{
    private readonly IBilletbestillingService _billetbestillingService;

    public BilletbestillingController(IBilletbestillingService billetbestillingService)
    {
        _billetbestillingService = billetbestillingService;
    }

    // Håndterer Get-forespørgsel om den valgte opførelse
    // og de tilhørende pladser i teatersalen
    [HttpGet("{id}")]
    public async Task<ActionResult<BilletbestillingDto>> HentBilletbestilling(int id)
    {
        var billetbestilling = await _billetbestillingService
            .HentBilletbestillingAsync(id);

        if (billetbestilling == null)
        {
            return NotFound();
        }

        return Ok(billetbestilling);
    }
}