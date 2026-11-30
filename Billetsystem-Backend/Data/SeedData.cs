using Billetsystem_Backend.Models;

namespace Billetsystem_Backend.Data;

public class SeedData
{
    public static void Initialize(BilletDbContext context)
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

        
        context.SaveChanges();
    }
}