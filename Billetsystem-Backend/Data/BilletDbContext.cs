using Billetsystem_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Data;

// DbContext til at håndtere forbindelsen mellem vores models
// og databasen ved hjælp af Entity Framework Core
public class BilletDbContext : DbContext
{
    // Modtager databasekonfigurationen
    public BilletDbContext(DbContextOptions<BilletDbContext> options) : base(options) {}
    
    // Definerer de models, der er tilknyttet tabellerne i databasen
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
    
    // Metode til yderligere konfiguration af databasens struktur (sikring mod dobbeltbookinger)
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Angiver tabelnavnet i databasen
        modelBuilder.Entity<Billet>().ToTable("Billetter");
        
        // Kombinationen af OpfoerelseId og PladsId skal være unik for at undgå dobbeltbooking
        modelBuilder.Entity<Billet>()
            .HasIndex(b => new { b.OpfoerelseId, b.PladsId })
            .IsUnique();
    }
}