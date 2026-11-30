using System.Runtime.CompilerServices;
using Billetsystem_Backend.Models;
using Microsoft.AspNetCore.Identity;

namespace Billetsystem_Backend.Data;

public class SeedData
{
    private static readonly PasswordHasher<Bruger> PasswordHasher = new();
    
    public static void Initialize(BilletDbContext context)
    {
        var adminRolle = new Rolle
        {
            Navn = "Administrator",
        };
        var kontrolloerRolle = new Rolle
        {
            Navn = "Billetkontrolløren",
        };
        
        if (!context.Roller.Any())
        {
            context.Roller.AddRange(
                adminRolle,
                kontrolloerRolle
            );
        }

        if (!context.Teatersale.Any())
        {
            context.Teatersale.AddRange(
                new Teatersal
                {
                    Navn = "Store sal",
                    Kapacitet = 420
                },
                new Teatersal
                {
                    Navn = "Lille sal",
                    Kapacitet = 140
                }
                );
        }
        
        if (!context.Priskategorier.Any())
        {
            context.Priskategorier.AddRange(
                new Priskategori
                {
                    Kategori = "A",
                    Pris = 320,
                    Farve = "Rød"
                },
                new Priskategori
                {
                    Kategori = "B",
                    Pris = 240,
                    Farve = "Gul"
                },
                new Priskategori
                {
                    Kategori = "C",
                    Pris = 150,
                    Farve = "Grøn"
                }
                );
        }
        
        if (!context.BilletTyper.Any())
        {
            context.BilletTyper.AddRange(
                new BilletType
                {
                    Type = "Voksen",
                    Beskrivelse = "Almindelig billet"
                },
                new BilletType
                {
                    Type = "Barn",
                    Beskrivelse = "Børn under 12 år (kategori C-pris)"
                }
                );
        }

        if (!context.Kunder.Any())
        {
            context.Kunder.AddRange(
                new Kunde
                {
                    Navn = "Jens Petersen",
                    Email = "Jens@mail.dk",
                    Telefon = 12345678
                },
                new Kunde
                {
                    Navn = "Anna Nielsen",
                    Email = "Anna@mail.dk",
                    Telefon = 87654321
                },
                new Kunde
                {
                    Navn = "Søren Hansen",
                    Email = "Soren@mail.dk",
                    Telefon = 13578642
                }
                );
        }

        if (!context.Brugere.Any())
        {
            var adminBruger = new Bruger
            {
                Email = "admin@mail.dk",
                Navn = "admin",
                Rolle = adminRolle
            };
            adminBruger.PasswordHash = PasswordHasher.HashPassword(adminBruger, "admin123");

            var kontrolloerBruger = new Bruger
            {
                Email = "kontrolloer@mail.dk",
                Navn = "kontrollør",
                Rolle = kontrolloerRolle
            };
            kontrolloerBruger.PasswordHash = PasswordHasher.HashPassword(adminBruger, "kontr123");
            
            context.Brugere.AddRange(
                adminBruger,
                kontrolloerBruger
            );
        }
        
        context.SaveChanges();
    }
}