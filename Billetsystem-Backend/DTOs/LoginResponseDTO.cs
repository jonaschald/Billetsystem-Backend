namespace Billetsystem_Backend.DTOs;

public class LoginResponseDTO
{
    public string Token { get; set; } = string.Empty;
    public string Navn { get; set; } = string.Empty;
    public string Rolle { get; set; } = string.Empty;
}