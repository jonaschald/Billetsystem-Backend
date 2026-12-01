using Billetsystem_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Billetsystem_Backend.Data;

public class BilletDbContext : DbContext
{
    public BilletDbContext(DbContextOptions<BilletDbContext> options)
        : base(options) {}
    
    public DbSet<Forestilling> Forestillinger => Set<Forestilling>();
    public DbSet<Teatersal> Teatersale => Set<Teatersal>();
    public DbSet<Opfoerelse> Opfoerelser => Set<Opfoerelse>();
    public DbSet<Plads> Pladser => Set<Plads>();
    public DbSet<Priskategori> Priskategorier => Set<Priskategori>();
}