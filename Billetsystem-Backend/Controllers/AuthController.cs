using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Billetsystem_Backend.Controllers;

// Controller til at håndtere HTTP-forespørgsler om login
// for administratoren og billetkontrolløren
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ITokenService _tokenService;

    public AuthController(IAuthService authService, ITokenService tokenService)
    {
        _authService = authService;
        _tokenService = tokenService;
    }

    // Håndterer Post-forespørgsel om login fra loginsiden
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult> Login(LoginDto loginDto)
    {
        // Validerer brugerens login oplysninger via AuthService
        var bruger = await _authService.LoginAsync(loginDto);

        // Returnerer en fejl, hvis login oplysningerne er forkerte
        if (bruger is null)
        {
            return Unauthorized(new { message = "Brugernavn eller kodeord er forkert" });
        }

        // Opretter et JWT-token via TokenService
        var token = _tokenService.OpretToken(bruger);

        // Returnerer brugerens token, navn og rolle til frontenden
        return Ok(new LoginSvarDto
        {
            Token = token,
            Navn = bruger.Navn,
            Rolle = bruger.Rolle.Navn,
        });
    }
}