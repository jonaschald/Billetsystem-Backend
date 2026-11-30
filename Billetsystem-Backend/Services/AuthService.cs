using Billetsystem_Backend.Data;
using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Services;

public class AuthService : IAuthService
{
    private readonly BilletDbContext _dbContext;
    private readonly PasswordHasher<Bruger> _passwordHasher = new();
    
    public AuthService(BilletDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Bruger?> LoginAsync(LoginDTO loginDto)
    {
        var bruger = await _dbContext.Brugere
            .Include(u => u.Rolle)
            .SingleOrDefaultAsync(u => u.Email == loginDto.UsernameOrEmail || u.Navn == loginDto.UsernameOrEmail);

        if (bruger is null)
        {
            return null;
        }

        var result = _passwordHasher.VerifyHashedPassword(bruger, bruger.PasswordHash, loginDto.Password);
        
        return result == PasswordVerificationResult.Success ? bruger : null;
    }
}