namespace Billetsystem_Backend.Models;

// Model til at definere, hvordan en opførelse gemmes i databasen
// Beskriver en opførelse af en forestilling på en bestemt dato og et bestemt tidspunkt
public class Opfoerelse
{
    public int Id { get; set; }
    public DateOnly Dato { get; set; }
    public string Tid { get; set; }
    public OpfoerelseStatus Status { get; set; }
    public int ForestillingId { get; set; }
    public Forestilling? Forestilling { get; set; }
}

// Definerer de mulige tilstande for en opførelse
public enum OpfoerelseStatus
{
    Åben,
    Lukket,
    Aflyst
}