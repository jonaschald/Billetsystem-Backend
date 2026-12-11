using Billetsystem_Backend.Models;

namespace Billetsystem_Backend.DTOs;

public class OpretOpfoerelseDto
{
    public int ForestillingId { get; set; }
    public DateOnly Dato { get; set; }
    public string Tid { get; set; } = string.Empty;
    public OpfoerelseStatus Status { get; set; }
}