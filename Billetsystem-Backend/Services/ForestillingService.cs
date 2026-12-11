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
    
    // Henter både offentlige og inviterede forestillinger til billetkontrolløren
    public async Task<List<ForestillingDto>> GetAlleForestillingerAsync()
    {
        return await _context.Forestillinger
            .Select(f => new ForestillingDto
            {
                Id = f.Id,
                Titel = f.Titel,
                KortBeskrivelse = f.KortBeskrivelse,
                BilledeUrl = f.BilledeUrl
            })
            .ToListAsync();
    }

    // Henter detalje om den valgte offentlige forestilling
    public async Task<ForestillingDetaljeDto?> GetDetaljerAsync(int id)
    {
        var forestilling = await _context.Forestillinger
            .AsNoTracking()
            .Where(f => f.Id == id && f.SalgsType == SalgsType.Offentligt)
            .Select(f => new ForestillingDetaljeDto
            {
                Id = f.Id,
                Titel = f.Titel,
                Beskrivelse = f.Beskrivelse,
                BilledeUrl = f.BilledeUrl
            })
            .FirstOrDefaultAsync();

        if (forestilling == null)
        {
            return null;
        }
 
        // Henter en liste med forestillingens opførsler
        forestilling.Opfoerelser = await _context.Opfoerelser
            .AsNoTracking()
            .Where(o => o.ForestillingId == id)
            .OrderBy(o => o.Dato)
            .ThenBy(o => o.Tid)
            .Select(o => new OpfoerelseDto
            {
                Id = o.Id,
                Dato = o.Dato,
                Tid = o.Tid
            })
            .ToListAsync();
            
        return forestilling;
    }
    
    // Henter alle pladser i den valgte teatersal
    public async Task<List<PladsDto>> GetPladserAsync(int teatersalId)
    {
        return await _context.Pladser
            .Where(p => p.TeatersalId == teatersalId)
            .Join(_context.Priskategorier,
                p => p.PriskategoriId,
                k => k.Id,
                (p, k) => new PladsDto {
                    Id = p.Id,
                    Raekke = p.Raekke,
                    PladsNummer = p.PladsNummer,
                    Omraade = p.Omraade,
                    BegraensetUdsigt = p.BegraensetUdsigt,
                    PriskategoriId = k.Id,
                    Kategori = k.Kategori,
                    Pris = k.Pris,
                    Farve = k.Farve,
                    ErSolgt = false
                }).ToListAsync();
    }
    
    // Opretter en ny forestilling i databasen
    public async Task<int> OpretForestillingAsync(OpretForestillingDto dto)
    {
        // Kontroller at den valgte teatersal findes
        var teatersalFindes = await _context.Teatersale.AnyAsync(t => t.Id == dto.TeatersalId);
        if (!teatersalFindes)
        {
            throw new ArgumentException("Den valgte teatersal findes ikke");
        }
        
        // Tjekke at oblikatoriske string felter er udfyldt
        if (string.IsNullOrWhiteSpace(dto.Titel) ||
            string.IsNullOrWhiteSpace(dto.KortBeskrivelse) ||
            string.IsNullOrWhiteSpace(dto.Beskrivelse))
        {
            throw new ArgumentException("Alle oblikatoriske felter skal udfyldes");
        }
        
        // Tjekker at at salgstype er valgt
        if (!Enum.IsDefined(dto.SalgsType))
        {
            throw new ArgumentException("Vælg salgstype");
        }
        
        // Opretter forestillinged ud fra oplysnigerne i Dto
        var forestilling = new Forestilling
        {
            Titel = dto.Titel.Trim(),
            TeatersalId = dto.TeatersalId,
            KortBeskrivelse = dto.KortBeskrivelse.Trim(),
            Beskrivelse = dto.Beskrivelse.Trim(),
            SalgsType = dto.SalgsType,
            BilledeUrl = dto.BilledeUrl
        };
        
        // Tilføjer forestillingen til databasen
        _context.Forestillinger.Add(forestilling);
        
        // Gemmer ændringerne i databasen
        await _context.SaveChangesAsync();
        
        //Retunere Id på ny oprettet forstilling
        return forestilling.Id;

    }
}