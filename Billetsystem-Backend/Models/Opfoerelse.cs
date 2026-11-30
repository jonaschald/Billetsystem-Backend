namespace Billetsystem_Backend.Models;

public class Opfoerelse
{
    public int Id { get; set; }
    public DateOnly Dato { get; set; }
    public string Tid { get; set; }
    public OpfoerelseStatus Status { get; set; }
    public int ForestillingId  { get; set; }
    public Forestilling? Forestilling { get; set; }
}

public enum OpfoerelseStatus
{
    Åben,
    Lukket,
    Aflyst
}