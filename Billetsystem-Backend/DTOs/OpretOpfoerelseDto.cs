using Billetsystem_Backend.Models;
namespace Billetsystem_Backend.DTOs;

// DTO til at definere, hvilke oplysninger der overføres fra
// Opret opførelser (administratorside 2) til backenden ved oprettelse af en opførelse
public class OpretOpfoerelseDto
{
    public int ForestillingId { get; set; }
    public DateOnly Dato { get; set; }
    public string Tid { get; set; } = string.Empty;
    public OpfoerelseStatus Status { get; set; }
}