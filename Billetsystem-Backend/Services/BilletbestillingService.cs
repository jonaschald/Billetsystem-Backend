using Billetsystem_Backend.Data;
using Billetsystem_Backend.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Services;

public class BilletbestillingService : IBilletbestillingService
{
    private BilletDbContext _context;
    public BilletbestillingService(BilletDbContext context)
    {
        _context = context;
    }
    
    // Henter oplysninger om den valgte opførsel og alle pladserne i den tilhørende sal
    public async Task<BilletbestillingDto?> GetBilletbestillingAsync(int id)
    {
        // Henter valgte opførsel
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
        
        // Henter Id på de pladser der er solgt til den opførelse der er valgt
        var solgtePladser = await  _context.Billetter
            .Where(b => b.OpfoerelseId == id)
            .Select(b => b.PladsId)
            .ToListAsync();
        
        // Henter alle pladserne i teatersalen og deres tilhørende pris kategorier
        var pladser = await _context.Pladser
            .Where(p => p.TeatersalId == teatersal.Id)
            .Join(_context.Priskategorier,
                p => p.PriskategoriId,
                k => k.Id,
                (p, k) => new PladsDto
                {
                    Id = p.Id,
                    Raekke = p.Raekke,
                    PladsNummer = p.PladsNummer,
                    Omraade = p.Omraade,
                    BegraensetUdsigt = p.BegraensetUdsigt,
                    PriskategoriId = k.Id,
                    Kategori = k.Kategori,
                    Pris = k.Pris,
                    Farve = k.Farve,
                    ErSolgt = solgtePladser.Contains(p.Id)
                })
            .ToListAsync();
        
        // Samler oplysningerne i vores Dto
        return new BilletbestillingDto
        {
            OpfoerelseId = opfoerelse.Id,
            ForestillingId = forestilling.Id,
            Titel = forestilling.Titel,
            Dato = opfoerelse.Dato,
            Tid = opfoerelse.Tid,
            TeatersalId = teatersal.Id,
            Teatersal  = teatersal.Navn,
            Kapacitet = teatersal.Kapacitet,
            AntalLedigePladser = pladser.Count(p => !p.ErSolgt),
            Pladser = pladser
        };
    }
}