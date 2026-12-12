namespace Billetsystem_Backend.Models;

// Model til at definere, hvordan en forestilling gemmes i databasen
// Beskriver en forestilling med tilhørende teatersal, beskrivelser og billede
public class Forestilling
{
    public int Id { get; set; }
    public string Titel { get; set; } = string.Empty;
    public int TeatersalId { get; set; }
    public Teatersal? Teatersal { get; set; }
    public string KortBeskrivelse { get; set; } = string.Empty;
    public string Beskrivelse { get; set; } = string.Empty;
    public SalgsType SalgsType { get; set; }
    public string BilledeUrl { get; set; } = string.Empty;
}

// Definerer de mulige tilstande for en forestilling
public enum SalgsType
{
    Offentligt, 
    Inviteret
}