using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Billetsystem_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BilletbestillingController : ControllerBase
{
    private IBilletbestillingService _billetbestillingService;
    public BilletbestillingController(IBilletbestillingService billetbestillingService)
    {
        _billetbestillingService = billetbestillingService;
    }
    
    //Henter oplysninger om den valgte opførsel og de tilhørende pladser i teatersalen til bestillingssiden
    [HttpGet("{id}")]
    public async Task<ActionResult<BilletbestillingDto>> GetBilletbestilling(int id)
    {
        var billetbestilling = await _billetbestillingService
            .GetBilletbestillingAsync(id);

        if (billetbestilling == null)
        {
            return NotFound();
            
        }
        
        return Ok(billetbestilling);
    }
}