using Billetsystem_Backend.DTOs;
using Billetsystem_Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Billetsystem_Backend.Controllers;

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
    
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult> Login(LoginDTO login)
    {
        var user = await _authService.LoginAsync(login);

        if (user is null)
            return Unauthorized(new { message = "Brugernavn eller password er forket" });
        
        var token = _tokenService.Create(user);
        
        return Ok(new LoginResponseDTO
        {
            Token = token,
            Navn = user.Navn,
            Rolle = user.Rolle.Navn,
        });
    }
}