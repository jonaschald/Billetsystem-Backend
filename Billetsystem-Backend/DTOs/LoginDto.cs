namespace Billetsystem_Backend.DTOs;

// DTO til at definere, hvilke loginoplysninger der overføres
// fra loginsiden til backenden ved login
public class LoginDto
{
    public string Kodeord { get; set; }
    public string NavnEllerEmail { get; set; }
}