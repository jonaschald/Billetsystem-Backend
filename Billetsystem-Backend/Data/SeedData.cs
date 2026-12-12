using Billetsystem_Backend.Models;
using Microsoft.AspNetCore.Identity;

namespace Billetsystem_Backend.Data;

// SeedData til at definere og tilføje startdata til databasen
public static class SeedData
{
    // Tilføjer brugerroller, hvis der ikke allerede findes roller i databasen
    private static void TilføjRoller(BilletDbContext context)
    {
        if (!context.Roller.Any())
        {
            context.Roller.AddRange(
                new Rolle
                {
                    Navn = "Administrator"
                },
                new Rolle
                {
                    Navn = "BilletKontrollør"
                }
            );

            context.SaveChanges();
        }
    }
    
    // Anvendes til at hashe brugernes kodeord, inden de gemmes i databasen
    private static readonly PasswordHasher<Bruger> PasswordHasher = new();
    
    // Tilføjer brugere med tilhørende roller og login oplysninger,
    // hvis der ikke allerede findes brugere i databasen
    private static void TilføjBrugere(BilletDbContext context)
    {
        if (!context.Brugere.Any())
        {
            var adminRolle = context.Roller.Single(p => p.Navn == "Administrator");
            var kontrolloerRolle = context.Roller.Single(p => p.Navn == "BilletKontrollør");

            var admin = new Bruger
            {
                Navn = "admin",
                Email = "admin@mail.dk",
                Rolle = adminRolle
            };

            var kontrolloer = new Bruger
            {
                Navn = "billetkontrol",
                Email = "billet@mail.dk",
                Rolle = kontrolloerRolle
            };

            var adminKodeordHash = PasswordHasher.HashPassword(admin, "admin123");
            var kontrolloerKodeordHash = PasswordHasher.HashPassword(kontrolloer, "kontrol123");
            
            admin.PasswordHash = adminKodeordHash;
            kontrolloer.PasswordHash = kontrolloerKodeordHash;
            
            context.Brugere.AddRange(
                admin,
                kontrolloer
            );
        }
    }

    // Tilføjer teatersale, hvis der ikke allerede findes teatersale i databasen
    private static void TilføjTeatersale(BilletDbContext context)
    {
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

        context.SaveChanges();
    }

    // Tilføjer priskategorier med tilhørende priser og farver,
    // hvis der ikke allerede findes priskategorier i databasen
    private static void TilføjPriskategorier(BilletDbContext context)
    {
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
    }

    // Tilføjer billettyper for voksne og børn,
    // hvis der ikke allerede findes billettyper i databasen
    private static void TilføjBilletTyper(BilletDbContext context)
    {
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
    }
    
    // Tilføjer forestillinger, hvis der ikke allerede findes forestillinger i databasen
    private static void TilføjForestillinger(BilletDbContext context)
    {
        if (context.Forestillinger.Any()) return;

        context.Forestillinger.AddRange(
            new Forestilling
            {
                Titel = "Hamlet – genopført",
                TeatersalId = 1,
                KortBeskrivelse = "Klassisk teaterforestilling om hævn, kærlighed og svigt.",
                Beskrivelse = "Oplev Shakespeares klassiske fortælling om prins Hamlet, der forsøger at finde sandheden om sin fars død. En spændende forestilling om hævn, kærlighed og svigt.",
                SalgsType = SalgsType.Offentligt,
                BilledeUrl = "/images/hamlet.png"
            },

            new Forestilling
            {
                Titel = "Frøken Julie",
                TeatersalId = 2,
                KortBeskrivelse = "Drama om kærlighed, magt og sociale forskelle.",
                Beskrivelse = "Et drama om den unge Julie og tjeneren Jean, der forelsker sig på trods af deres forskellige sociale baggrunde. En fortælling om kærlighed, magt og svære valg.",
                SalgsType = SalgsType.Offentligt, 
                BilledeUrl = "/images/frkjulie.png"
            },

            new Forestilling
            {
                Titel = "Julekalender på scenen",
                TeatersalId = 2,
                KortBeskrivelse = "Hyggelig familieforestilling med juleeventyr, humor og spænding.",
                Beskrivelse = "En hyggelig juleforestilling for hele familien. Følg en gruppe børn, der forsøger at redde julen gennem sjove og spændende oplevelser.",
                SalgsType = SalgsType.Offentligt, 
                BilledeUrl = "/images/julekalender.png"
            },

            new Forestilling
            {
                Titel = "Kammerkammerat",
                TeatersalId = 2,
                KortBeskrivelse = "Monolog med én skuespiller om venskab, ensomhed og livets udfordringer.",
                Beskrivelse = "En monolog om venskab, ensomhed og livets oplevelser. Med både humor og alvor fortæller én skuespiller en personlig historie.",
                SalgsType = SalgsType.Offentligt, 
                BilledeUrl = "/images/kammerkammerat.png"
            },

            new Forestilling
            {
                Titel = "Opera i parketten",
                TeatersalId = 1,
                KortBeskrivelse = "Musikalsk koncertforestilling med kendte operastykker og smukke melodier.",
                Beskrivelse = "En musikalsk aften med kendte operastykker og smukke melodier. Oplev fortællinger om kærlighed, glæde og sorg gennem sang og musik.",
                SalgsType = SalgsType.Offentligt,
                BilledeUrl = "/images/opera.png"
            },

            new Forestilling
            {
                Titel = "Sæsonafslutning: Galla",
                TeatersalId = 1,
                KortBeskrivelse = "Festlig sæsonafslutning med musik og underholdning for inviterede gæster.",
                Beskrivelse = "En festlig afslutning på teatersæsonen for inviterede gæster. Aftenen byder på musik, underholdning og højdepunkter fra årets forestillinger.",
                SalgsType = SalgsType.Inviteret, 
                BilledeUrl = "/images/galla.png"
            }
        );
        context.SaveChanges();
    }

    // Tilføjer opførelser med tilhørende forestillinger,
    // hvis der ikke allerede findes opførelser i databasen
    private static void TilføjOpfoerelser(BilletDbContext context)
    {
        if (context.Opfoerelser.Any()) return;
        
        context.Opfoerelser.AddRange(
            
        // Forestilling 1
        new Opfoerelse { Id = 1, ForestillingId = 1, Dato = new DateOnly(2027, 9, 2), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 2, ForestillingId = 1, Dato = new DateOnly(2027, 9, 3), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 3, ForestillingId = 1, Dato = new DateOnly(2027, 9, 4), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 4, ForestillingId = 1, Dato = new DateOnly(2027, 9, 9), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 5, ForestillingId = 1, Dato = new DateOnly(2027, 9, 10), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 6, ForestillingId = 1, Dato = new DateOnly(2027, 9, 11), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 7, ForestillingId = 1, Dato = new DateOnly(2027, 9, 16), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 8, ForestillingId = 1, Dato = new DateOnly(2027, 9, 17), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 9, ForestillingId = 1, Dato = new DateOnly(2027, 9, 18), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 10, ForestillingId = 1, Dato = new DateOnly(2027, 9, 23), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 11, ForestillingId = 1, Dato = new DateOnly(2027, 9, 24), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 12, ForestillingId = 1, Dato = new DateOnly(2027, 9, 25), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 13, ForestillingId = 1, Dato = new DateOnly(2027, 9, 30), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 14, ForestillingId = 1, Dato = new DateOnly(2027, 10, 1), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 15, ForestillingId = 1, Dato = new DateOnly(2027, 10, 2), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 16, ForestillingId = 1, Dato = new DateOnly(2027, 10, 7), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 17, ForestillingId = 1, Dato = new DateOnly(2027, 10, 8), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 18, ForestillingId = 1, Dato = new DateOnly(2027, 10, 9), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 19, ForestillingId = 1, Dato = new DateOnly(2027, 10, 14), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 20, ForestillingId = 1, Dato = new DateOnly(2027, 10, 15), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 21, ForestillingId = 1, Dato = new DateOnly(2027, 10, 16), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 22, ForestillingId = 1, Dato = new DateOnly(2027, 10, 21), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 23, ForestillingId = 1, Dato = new DateOnly(2027, 10, 22), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 24, ForestillingId = 1, Dato = new DateOnly(2027, 10, 23), Tid = "19:00", Status = OpfoerelseStatus.Åben },

        // Forestilling 2
        new Opfoerelse { Id = 25, ForestillingId = 2, Dato = new DateOnly(2027, 11, 6), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 26, ForestillingId = 2, Dato = new DateOnly(2027, 11, 13), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 27, ForestillingId = 2, Dato = new DateOnly(2027, 11, 20), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 28, ForestillingId = 2, Dato = new DateOnly(2027, 11, 27), Tid = "19:00", Status = OpfoerelseStatus.Åben },

        // Forestilling 3
        new Opfoerelse { Id = 29, ForestillingId = 3, Dato = new DateOnly(2027, 12, 4), Tid = "14:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 30, ForestillingId = 3, Dato = new DateOnly(2027, 12, 4), Tid = "16:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 31, ForestillingId = 3, Dato = new DateOnly(2027, 12, 5), Tid = "14:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 32, ForestillingId = 3, Dato = new DateOnly(2027, 12, 5), Tid = "16:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 33, ForestillingId = 3, Dato = new DateOnly(2027, 12, 11), Tid = "14:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 34, ForestillingId = 3, Dato = new DateOnly(2027, 12, 11), Tid = "16:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 35, ForestillingId = 3, Dato = new DateOnly(2027, 12, 12), Tid = "14:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 36, ForestillingId = 3, Dato = new DateOnly(2027, 12, 12), Tid = "16:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 37, ForestillingId = 3, Dato = new DateOnly(2027, 12, 18), Tid = "14:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 38, ForestillingId = 3, Dato = new DateOnly(2027, 12, 18), Tid = "16:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 39, ForestillingId = 3, Dato = new DateOnly(2027, 12, 19), Tid = "14:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 40, ForestillingId = 3, Dato = new DateOnly(2027, 12, 19), Tid = "16:00", Status = OpfoerelseStatus.Åben },

        // Forestilling 4
        new Opfoerelse { Id = 41, ForestillingId = 4, Dato = new DateOnly(2028, 2, 5), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 42, ForestillingId = 4, Dato = new DateOnly(2028, 2, 12), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 43, ForestillingId = 4, Dato = new DateOnly(2028, 2, 19), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 44, ForestillingId = 4, Dato = new DateOnly(2028, 2, 26), Tid = "19:00", Status = OpfoerelseStatus.Åben },

        // Forestilling 5
        new Opfoerelse { Id = 45, ForestillingId = 5, Dato = new DateOnly(2028, 3, 4), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 46, ForestillingId = 5, Dato = new DateOnly(2028, 3, 12), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 47, ForestillingId = 5, Dato = new DateOnly(2028, 3, 18), Tid = "19:00", Status = OpfoerelseStatus.Åben },
        new Opfoerelse { Id = 48, ForestillingId = 5, Dato = new DateOnly(2028, 3, 25), Tid = "19:00", Status = OpfoerelseStatus.Åben },

        // Forestilling 6
        new Opfoerelse { Id = 49, ForestillingId = 6, Dato = new DateOnly(2028, 5, 20), Tid = "19:00", Status = OpfoerelseStatus.Åben }
        );
    }
    
    // Metode til at initialisere databasen med startdata
    public static void Initialize(BilletDbContext context)
    {
        // Tilføj brugerroller
        TilføjRoller(context);
        
        // Tilføj brugere
        TilføjBrugere(context);
        
        // Tilføj teatersale
        TilføjTeatersale(context);
        
        // Tilføj priskategorier
        TilføjPriskategorier(context);
        
        //Tilføj billetTyper
        TilføjBilletTyper(context);
        
        // Tilføj forestillinger
        TilføjForestillinger(context);
        
        // Tilføj opførelser
        TilføjOpfoerelser(context);
        
        // Gemmer ændringerne i databasen
        context.SaveChanges();
        
        // Henter eksisterende teatersale
        var storeSal = context.Teatersale.Single(t => t.Id == 1);
        var lilleSal = context.Teatersale.Single(t => t.Id == 2);

        // Henter eksisterende priskategorier
        var kategoriA = context.Priskategorier.Single(p => p.Id == 1);
        var kategoriB = context.Priskategorier.Single(p => p.Id == 2);
        var kategoriC = context.Priskategorier.Single(p => p.Id == 3);
        
        // Kontrollere om der allerede findes pladser i databasen
        if (context.Pladser.Any()) return;
        
        // Hvis der ikke er pladser opretters de:
        // STORE SAL - PARKET (320 pladser)
        for (int raekke = 1; raekke <= 16; raekke++)
        {
            for (int plads = 1; plads <= 20; plads++)
            {
                var priskategori = kategoriB;
                bool begraensetUdsigt = false;

                // Række 5-12 har priskategori A
                if (raekke >= 5 && raekke <= 12)
                {
                    priskategori = kategoriA;
                }

                // Række 15 og 16, plads 10 og 11,
                // har begrænset udsigt og priskategori C
                if ((raekke == 15 || raekke == 16) &&
                    (plads == 10 || plads == 11))
                {
                    priskategori = kategoriC;
                    begraensetUdsigt = true;
                }

                context.Pladser.Add(new Plads
                {
                    Teatersal = storeSal,
                    Raekke = $"R{raekke}",
                    PladsNummer = plads,
                    Omraade = "Parket",
                    Priskategori = priskategori,
                    BegraensetUdsigt = begraensetUdsigt
                });
            }
        }


        // STORE SAL - BALKON (100 pladser)
        for (int raekke = 1; raekke <= 8; raekke++)
        {
            // Række 1-4 har 12 pladser
            // Række 5-8 har 13 pladser
            int antalPladser = 12;

            if (raekke >= 5)
            {
                antalPladser = 13;
            }

            for (int plads = 1; plads <= antalPladser; plads++)
            {
                var priskategori = kategoriC;

                // Første række har priskategori B
                if (raekke == 1)
                {
                    priskategori = kategoriB;
                }

                context.Pladser.Add(new Plads
                {
                    Teatersal = storeSal,
                    Raekke = $"B{raekke}",
                    PladsNummer = plads,
                    Omraade = "Balkon",
                    Priskategori = priskategori,
                    BegraensetUdsigt = false
                });
            }
        }
        
        // LILLE SAL - PARKET (140 pladser)
        for (int raekke = 1; raekke <= 10; raekke++)
        {
            for (int plads = 1; plads <= 14; plads++)
            {
                context.Pladser.Add(new Plads
                {
                    Teatersal = lilleSal,
                    Raekke = $"R{raekke}",
                    PladsNummer = plads,
                    Omraade = "Parket",
                    Priskategori = kategoriB,
                    BegraensetUdsigt = false
                });
            }
        }

        // Gemmer alle pladser i databasen
        context.SaveChanges();
    }
}