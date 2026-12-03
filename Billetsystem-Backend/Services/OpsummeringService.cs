using Billetsystem_Backend.Data;
using Billetsystem_Backend.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Services;

public class OpsummeringService : IOpsummeringService
{
    private BilletDbContext _context;

    public OpsummeringService(BilletDbContext context)
    {
        _context = context;
    }

    // Metode der henter oplysninger om den valgte opførelse
    public async Task<OpsummeringDto?> GetOpsummeringAsync(int id)
    {
        // Henter den valgte opførelse
        var opfoerelse = await _context.Opfoerelser
            .FirstOrDefaultAsync(o => o.Id == id);

        if (opfoerelse == null)
            return null;

        // Henter den tilhørende forestilling
        var forestilling = await _context.Forestillinger
            .FirstOrDefaultAsync(f => f.Id == opfoerelse.ForestillingId);

        if (forestilling == null)
            return null;

        // Henter den tilhørende teatersal
        var teatersal = await _context.Teatersale
            .FirstOrDefaultAsync(t => t.Id == forestilling.TeatersalId);

        if (teatersal == null)
            return null;

        // Samler oplysningerne i vores DTO
        return new OpsummeringDto
        {
            OpfoerelseId = opfoerelse.Id,
            Titel = forestilling.Titel,
            Dato = opfoerelse.Dato,
            Tid = opfoerelse.Tid,
            Teatersal = teatersal.Navn
        };
    }
}