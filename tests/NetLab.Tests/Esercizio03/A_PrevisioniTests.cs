using NetLab.Esercizio03;
using NetLab.Tests.Infrastruttura;
using P = NetLab.Esercizio03.Previsioni03;

namespace NetLab.Tests.Esercizio03;

/// <summary>Parte A: le risposte vengono confrontate (con qualche sinonimo accettato) con quelle attese.</summary>
public class A_PrevisioniTests
{
    [Fact]
    public void A1_TipoDiTest() => Accetta(P.A1_TipoDiTest, "A1",
        "Un test che parla con database e SMTP veri è un test di integrazione, non uno unit test isolato.",
        "integrazione", "test di integrazione", "integration");

    [Fact]
    public void A2_ClasseDaModificare() => Accetta(P.A2_ClasseDaModificare, "A2",
        "L'invio è creato dentro OrdineServiceAccoppiato: per passare a SMS devi modificare quella classe di business.",
        "ordineserviceaccoppiato");

    [Fact]
    public void A3_IEmailSenderRispettaDip() => Accetta(P.A3_IEmailSenderRispettaDip, "A3",
        "La firma obbliga a conoscere host e porta SMTP: è un'astrazione che perde, non un contratto del client.",
        "no", "falso", "false");

    [Fact]
    public void A4_ChiPossiedeAstrazione() => Accetta(P.A4_ChiPossiedeAstrazione, "A4",
        "L'astrazione appartiene a chi la usa (il client / il servizio di alto livello), non al dettaglio SMTP.",
        "client", "il client", "servizio", "il servizio", "alto livello", "chi la usa");

    [Fact]
    public void A5_ParametroOTimeProvider() => Accetta(P.A5_ParametroOTimeProvider, "A5",
        "Se il chiamante possiede già la data, è un input: va nel parametro. TimeProvider serve quando il significato è 'adesso'.",
        "parametro", "un parametro");

    [Fact]
    public void A6_CostruttoreConcretoEDip() => Accetta(P.A6_CostruttoreConcretoEDip, "A6",
        "È DI (la dipendenza arriva dal costruttore) ma non DIP: il tipo è ancora una classe concreta di infrastruttura.",
        "no", "falso", "false");

    private static void Accetta(string? previsto, string nome, string suggerimento, params string[] accettate)
    {
        if (previsto is null)
        {
            Verifica.Previsione<string?>(null, accettate[0], nome, suggerimento, Verifica.Previsioni03);
            return;
        }

        var n = previsto.Trim().ToLowerInvariant();
        if (accettate.Any(a => n == a || n.Contains(a)))
            return;

        Verifica.Previsione(previsto, accettate[0], nome, suggerimento, Verifica.Previsioni03);
    }
}
