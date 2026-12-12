namespace Billetsystem_Backend.DTOs;

// DTO til at definere, hvilke oplysninger om en opførelse
// der overføres fra backenden til forestillingens detaljeside (kundeside 2)
public class OpfoerelseDto
{
    public int Id { get; set; }
    public DateOnly Dato { get;set; }
    public string Tid { get; set; }
    
}