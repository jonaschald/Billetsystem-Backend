using Billetsystem_Backend.Data;
using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Services;

// Service til at håndtere login og validering af brugerens loginoplysninger
public class AuthService : IAuthService
{
    private readonly BilletDbContext _dbContext;
    private readonly PasswordHasher<Bruger> _passwordHasher = new();

    public AuthService(BilletDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Kontrollerer brugerens loginoplysninger fra loginsiden
    public async Task<Bruger?> LoginAsync(LoginDto loginDto)
    {
        // Henter brugeren og den tilhørende rolle ud fra navn eller e-mail
        var bruger = await _dbContext.Brugere
            .Include(b => b.Rolle)
            .SingleOrDefaultAsync(b =>
                b.Email == loginDto.NavnEllerEmail ||
                b.Navn == loginDto.NavnEllerEmail);

        // Returnerer null, hvis brugeren ikke findes
        if (bruger is null)
        {
            return null;
        }

        // Kontrollerer det indtastede kodeord mod brugerens gemte PasswordHash
        var resultat = _passwordHasher.VerifyHashedPassword(
            bruger, bruger.PasswordHash, loginDto.Kodeord);

        // Returnerer brugeren, hvis kodeordskontrollen lykkes
        return resultat == PasswordVerificationResult.Success ? bruger : null;
    }
}