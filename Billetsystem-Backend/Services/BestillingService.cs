using Billetsystem_Backend.Data;
using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Services;

public class BestillingService : IBestillingService
{
    private readonly BilletDbContext _context;

    public BestillingService(BilletDbContext context)
    {
        _context = context;
    }

    public async Task<Bestilling> OpretBestillingAsync(OpretBestillingDto dto)
    {
        // Kontrollerer kundens oplysninger
        if (string.IsNullOrWhiteSpace(dto.KundeNavn) || string.IsNullOrWhiteSpace(dto.KundeEmail))
        {
            throw new ArgumentException("Navn og e-mail skal udfyldes.");
        }

        // Kontrollerer antallet af billetter
        int antalBilletter = dto.VoksenBilletter + dto.BoerneBilletter;

        if (dto.VoksenBilletter < 0 || dto.BoerneBilletter < 0 || antalBilletter <= 0 ||
            dto.PladsIds.Count != antalBilletter || dto.PladsIds.Distinct().Count() != antalBilletter)
        {
            throw new ArgumentException("Antallet af billetter og pladser stemmer ikke overens.");
        }

        // Henter den valgte opførelse og tilhørende forestilling
        var opfoerelse = await _context.Opfoerelser
            .Include(o => o.Forestilling)
            .FirstOrDefaultAsync(o => o.Id == dto.OpfoerelseId);

        if (opfoerelse == null || opfoerelse.Forestilling == null)
        {
            throw new ArgumentException("Opførelsen findes ikke.");
        }

        // Kontrollerer om opførelsen er åben for billetsalg
        if (opfoerelse.Status != OpfoerelseStatus.Åben)
        {
            throw new InvalidOperationException("Opførelsen er ikke åben for billetsalg.");
        }

        // Henter de valgte pladser og deres priskategorier
        var pladser = await _context.Pladser
            .Include(p => p.Priskategori)
            .Where(p => dto.PladsIds.Contains(p.Id))
            .ToListAsync();

        if (pladser.Count != antalBilletter)
        {
            throw new ArgumentException("En eller flere pladser findes ikke.");
        }

        // Kontrollerer om pladserne tilhører den rigtige teatersal
        if (pladser.Any(p => p.TeatersalId != opfoerelse.Forestilling.TeatersalId))
        {
            throw new ArgumentException("Pladserne tilhører ikke den valgte teatersal.");
        }

        // Kontrollerer om pladserne allerede er solgt
        var erSolgt = await _context.Billetter
            .AnyAsync(b => b.OpfoerelseId == dto.OpfoerelseId &&
                           dto.PladsIds.Contains(b.PladsId));

        if (erSolgt)
        {
            throw new InvalidOperationException("En eller flere pladser er allerede solgt.");
        }

        // Henter billettyperne
        var voksenType = await _context.BilletTyper
            .FirstAsync(b => b.Type == "Voksen");

        var boerneType = await _context.BilletTyper
            .FirstAsync(b => b.Type == "Barn");

        // Henter prisen for en børnebillet
        var boernePris = await _context.Priskategorier
            .Where(p => p.Kategori == "C")
            .Select(p => p.Pris)
            .FirstAsync();
        
        // Tjekker om kunden allerede findes i databasen 
        var email = dto.KundeEmail.Trim().ToLower();
        var kunde = await _context.Kunder.FirstOrDefaultAsync(k => k.Email.ToLower() == email);
        
        // Opretter kun en ny kunde hvis kunden ikke findes i databasen
        if (kunde == null)
        {
            kunde = new Kunde
            {
                Navn = dto.KundeNavn.Trim(),
                Email = email,
                Telefon = string.IsNullOrWhiteSpace(dto.KundeTelefon) ? null : dto.KundeTelefon.Trim()
            };
            _context.Kunder.Add(kunde);
        }

        // Opretter bestillingen
        var bestilling = new Bestilling
        {
            Kunde = kunde,
            Opfoerelse = opfoerelse,
            BestillingDato = DateTime.UtcNow,
            BestillingStatus = BestillingStatus.Bestilt,
            TotalPris = 0
        };

        // Opretter en billet for hver valgt plads
        for (int i = 0; i < dto.PladsIds.Count; i++)
        {
            var plads = pladser.First(p => p.Id == dto.PladsIds[i]);

            bool erVoksen = i < dto.VoksenBilletter;

            int pris = erVoksen ? plads.Priskategori!.Pris : boernePris;

            var billet = new Billet
            {
                Bestilling = bestilling,
                Opfoerelse = opfoerelse,
                OpfoerelseId = opfoerelse.Id,
                BilletType = erVoksen ? voksenType : boerneType,
                Plads = plads,
                PladsId = plads.Id,
                Pris = pris
            };

            // Tilføjer billetprisen til bestillingens totalpris
            bestilling.TotalPris += pris;

            _context.Billetter.Add(billet);
        }

        // Tilføjer bestillingen
        _context.Bestillinger.Add(bestilling);

        // Gemmer kunden, bestillingen og billetterne i databasen
        await _context.SaveChangesAsync();

        // Returnerer bestillingsoplysningerne til frontenden
        return bestilling;
    }
}