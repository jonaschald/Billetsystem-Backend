using Billetsystem_Backend.Data;
using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Services;

// Service til at håndtere hentning og oprettelse af opførelser
// på Opret opførelser (administratorside 2)
public class OpfoerelseService : IOpfoerelseService
{
    private readonly BilletDbContext _context;

    public OpfoerelseService(BilletDbContext context)
    {
        _context = context;
    }

    // Henter alle forestillinger til dropdown-menuen på Opret opførelser
    public async Task<List<ForestillingDto>> HentAlleForestillingerAsync()
    {
        return await _context.Forestillinger
            .OrderBy(f => f.Titel)
            .Select(f => new ForestillingDto
            {
                Id = f.Id,
                Titel = f.Titel,
                KortBeskrivelse = f.KortBeskrivelse,
                BilledeUrl = f.BilledeUrl
            })
            .ToListAsync();
    }

    // Henter alle opførelser og deres tilhørende forestillinger
    // til opførelsesoversigten på Opret opførelser
    public async Task<List<OpfoerelseOversigtDto>> HentOpfoerelserAsync()
    {
        var opfoerelser = await _context.Opfoerelser
            .Include(o => o.Forestilling)
            .OrderBy(o => o.Dato)
            .ThenBy(o => o.Tid)
            .ToListAsync();

        return opfoerelser.Select(o => new OpfoerelseOversigtDto
        {
            Id = o.Id,
            ForestillingId = o.ForestillingId,
            ForestillingTitel = o.Forestilling!.Titel,
            Dato = o.Dato,
            Tid = o.Tid,
            Status = o.Status.ToString()
        }).ToList();
    }

    // Opretter en ny opførelse fra Opret opførelser
    public async Task<int> OpretOpfoerelseAsync(OpretOpfoerelseDto dto)
    {
        // Kontrollerer, om den valgte forestilling findes
        var forestillingFindes = await _context.Forestillinger
            .AnyAsync(f => f.Id == dto.ForestillingId);

        if (!forestillingFindes)
        {
            throw new ArgumentException("Den valgte forestilling findes ikke.");
        }

        // Kontrollerer, om dato og tidspunkt er udfyldt
        if (dto.Dato == default || string.IsNullOrWhiteSpace(dto.Tid))
        {
            throw new ArgumentException("Dato og tidspunkt skal udfyldes.");
        }

        // Kontrollerer, om tidspunktet er gyldigt
        if (!TimeOnly.TryParse(dto.Tid, out var tidspunkt))
        {
            throw new ArgumentException("Tidspunktet er ugyldigt.");
        }

        // Kontrollerer, om status er gyldig
        if (!Enum.IsDefined(dto.Status))
        {
            throw new ArgumentException("Vælg en gyldig status.");
        }

        // Opretter opførelsen ud fra oplysningerne i DTO'en
        var opfoerelse = new Opfoerelse
        {
            ForestillingId = dto.ForestillingId,
            Dato = dto.Dato,
            Tid = tidspunkt.ToString("HH:mm"),
            Status = dto.Status
        };

        // Tilføjer opførelsen til databasen
        _context.Opfoerelser.Add(opfoerelse);

        // Gemmer ændringerne i databasen
        await _context.SaveChangesAsync();

        // Returnerer id på den nyoprettede opførelse
        return opfoerelse.Id;
    }
}