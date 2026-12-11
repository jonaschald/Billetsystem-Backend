using Billetsystem_Backend.Data;
using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Services;

public class OpfoerelseService : IOpfoerelseService
{
    private BilletDbContext _context;

    public OpfoerelseService(BilletDbContext context)
    {
        _context = context;
    }

    // Henter alle forestillinger til admin dropdown-menu på opret forestilling siden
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

    // Henter alle opførelser og deres tilhørende forestilling til admin tabel på opret forestilling siden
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

    // Opretter en ny opførelse i databasen fra Admin opret forestilling siden
    public async Task<int> OpretOpfoerelseAsync(OpretOpfoerelseDto dto)
    {
        // Kontrollerer at den valgte forestilling findes
        var forestillingFindes = await _context.Forestillinger
            .AnyAsync(f => f.Id == dto.ForestillingId);

        if (!forestillingFindes)
        {
            throw new ArgumentException("Den valgte forestilling findes ikke.");
        }

        // Kontrollerer at dato og tidspunkt er udfyldt
        if (dto.Dato == default || string.IsNullOrWhiteSpace(dto.Tid))
        {
            throw new ArgumentException("Dato og tidspunkt skal udfyldes.");
        }

        // Kontrollerer at tidspunktet er gyldigt
        if (!TimeOnly.TryParse(dto.Tid, out var tidspunkt))
        {
            throw new ArgumentException("Tidspunktet er ugyldigt.");
        }

        // Kontrollerer at status er gyldig
        if (!Enum.IsDefined(dto.Status))
        {
            throw new ArgumentException("Vælg en gyldig status.");
        }

        // Opretter opførelsen ud fra oplysningerne i DTO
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

        // Returnerer id på den nye opførelse
        return opfoerelse.Id;
    }
}