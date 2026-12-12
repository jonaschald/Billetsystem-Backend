using Billetsystem_Backend.Data;
using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Services;

// Service til at håndtere hentning og oprettelse af forestillinger
public class ForestillingService : IForestillingService
{
    private readonly BilletDbContext _context;

    public ForestillingService(BilletDbContext context)
    {
        _context = context;
    }

    // Henter offentlige forestillinger til forestillingsoversigten (kundeside 1)
    public async Task<List<ForestillingDto>> HentForestillingerAsync()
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

    // Henter både offentlige og inviterede forestillinger til billetkontrollørsiden
    public async Task<List<ForestillingDto>> HentAlleForestillingerAsync()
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

    // Henter detaljer om den valgte offentlige forestilling (kundeside 2)
    public async Task<ForestillingDetaljeDto?> HentDetaljerAsync(int id)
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

        // Henter forestillingens tilhørende opførelser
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

    // Henter alle pladser i den valgte teatersal til pladskortet
    // på Opret forestilling (administratorside 1)
    public async Task<List<PladsDto>> HentPladserAsync(int teatersalId)
    {
        return await _context.Pladser
            .Where(p => p.TeatersalId == teatersalId)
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
                    ErSolgt = false
                })
            .ToListAsync();
    }

    // Opretter en ny forestilling fra Opret forestilling (administratorside 1)
    public async Task<int> OpretForestillingAsync(OpretForestillingDto dto)
    {
        // Kontrollerer, om den valgte teatersal findes
        var teatersalFindes = await _context.Teatersale
            .AnyAsync(t => t.Id == dto.TeatersalId);

        if (!teatersalFindes)
        {
            throw new ArgumentException("Den valgte teatersal findes ikke");
        }

        // Kontrollerer, om de obligatoriske tekstfelter er udfyldt
        if (string.IsNullOrWhiteSpace(dto.Titel) ||
            string.IsNullOrWhiteSpace(dto.KortBeskrivelse) ||
            string.IsNullOrWhiteSpace(dto.Beskrivelse))
        {
            throw new ArgumentException("Alle obligatoriske felter skal udfyldes");
        }

        // Kontrollerer, om salgstypen er gyldig
        if (!Enum.IsDefined(dto.SalgsType))
        {
            throw new ArgumentException("Vælg salgstype");
        }

        // Opretter forestillingen ud fra oplysningerne i DTO'en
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

        // Returnerer id på den nyoprettede forestilling
        return forestilling.Id;
    }
}