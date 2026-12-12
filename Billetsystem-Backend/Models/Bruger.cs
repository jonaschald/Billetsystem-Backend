namespace Billetsystem_Backend.Models;

// Model til at definere, hvordan en bruger gemmes i databasen
// Beskriver en bruger med loginoplysninger og en tilknyttet rolle
public class Bruger
{
    public int  Id { get; set; }
    public string Navn { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public required Rolle Rolle { get; set; }
}