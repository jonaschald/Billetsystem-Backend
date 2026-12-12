namespace Billetsystem_Backend.DTOs;

// DTO til at definere, hvilke oplysninger om brugeren der overføres
// fra backenden til frontenden ved et vellykket login
public class LoginSvarDto
{
    public string Token { get; set; } = string.Empty;
    public string Navn { get; set; } = string.Empty;
    public string Rolle { get; set; } = string.Empty;
}