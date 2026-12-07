using Billetsystem_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Data;

public class BilletDbContext : DbContext
{
    public BilletDbContext(DbContextOptions<BilletDbContext> options) : base(options) {}
    public DbSet<Forestilling> Forestillinger => Set<Forestilling>();
    public DbSet<Teatersal> Teatersale => Set<Teatersal>();
    public DbSet<Opfoerelse> Opfoerelser => Set<Opfoerelse>();
    public DbSet<Plads> Pladser => Set<Plads>();
    public DbSet<Priskategori> Priskategorier => Set<Priskategori>();
    public DbSet<Kunde> Kunder => Set<Kunde>();
    public DbSet<Bestilling> Bestillinger => Set<Bestilling>();
    public DbSet<Billet> Billetter => Set<Billet>();
    public DbSet<BilletType> BilletTyper => Set<BilletType>();
    public DbSet<Bruger> Brugere => Set<Bruger>();
    public DbSet<Rolle> Roller => Set<Rolle>();
    
    // Metode til at undgå dobbeltbooking
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Angiver tabelnavnet i databasen
        modelBuilder.Entity<Billet>().ToTable("Billetter");

        // Sikrer, at en plads ikke kan sælges flere gange
        // til den samme opførelse
        modelBuilder.Entity<Billet>()
            .HasIndex(b => new { b.OpfoerelseId, b.PladsId })
            .IsUnique();
    }
}