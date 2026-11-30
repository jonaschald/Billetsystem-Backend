using Billetsystem_Backend.Data;
using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Services;

public class ForestillingService : IForestillingService
{
    private BilletDbContext _context;

    public ForestillingService(BilletDbContext context)
    {
        _context = context;
    }
    
    // Henter en liste med offentlige forestillinger fra databasen til kunde forsiden
    public async Task<List<ForestillingDto>> GetForestillingerAsync()
    {
        return await _context.Forestillinger
            .Where(f => f.SalgsType == SalgsType.Offentligt)
            .Select(f => new ForestillingDto
            {
                Id = f.Id,
                Titel = f.Titel,
                KortBeskrivelse = f.KortBeskrivelse,
                BilledeUrl = f.BilledeUrl
            })
            .ToListAsync();
    }
}