using Billetsystem_Backend.Models;

namespace Billetsystem_Backend.Data;

public class SeedData
{
    public static void Initialize(BilletDbContext context)
    {
        if (context.Pladser.Any()) return;

        // Henter eksisterende teatersale
        var storeSal = context.Teatersale.Single(t => t.Id == 1);
        var lilleSal = context.Teatersale.Single(t => t.Id == 2);

        // Henter eksisterende priskategorier
        var kategoriA = context.Priskategorier.Single(p => p.Id == 1);
        var kategoriB = context.Priskategorier.Single(p => p.Id == 2);
        var kategoriC = context.Priskategorier.Single(p => p.Id == 3);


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