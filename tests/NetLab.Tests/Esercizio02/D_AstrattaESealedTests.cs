using NetLab.Dominio;
using NetLab.Tests.Infrastruttura;

namespace NetLab.Tests.Esercizio02;

/// <summary>Parte D: classe astratta con logica condivisa, classi sealed.</summary>
public class D_AstrattaESealedTests
{
    private const string Traccia = Verifica.Traccia02;

    [Fact]
    public void Gerarchia_interfaccia_astratta_e_sealed()
    {
        // Test già verde: la struttura dei tipi è già dichiarata, guardala e confrontala con la teoria.
        Assert.True(typeof(IScontoStrategia).IsInterface);
        Assert.True(typeof(ScontoBase).IsAbstract);
        Assert.True(typeof(ScontoBase).IsClass);
        Assert.True(typeof(IScontoStrategia).IsAssignableFrom(typeof(ScontoBase)));
        Assert.True(typeof(IScontoStrategia).IsAssignableFrom(typeof(ScontoPercentuale)));
        Assert.True(typeof(IScontoStrategia).IsAssignableFrom(typeof(ScontoNullo)));
        Assert.True(typeof(ScontoPercentuale).IsSealed);
        Assert.True(typeof(ScontoFisso).IsSealed);
        Assert.True(typeof(ScontoNullo).IsSealed);
        Assert.False(typeof(ScontoNullo).IsSubclassOf(typeof(ScontoBase)),
            "ScontoNullo implementa l'interfaccia direttamente, senza ereditare da ScontoBase.");
        Assert.False(typeof(IScontoStrategia).IsAssignableFrom(typeof(Carrello)),
            "Il carrello HA uno sconto (composizione), non È uno sconto (ereditarietà).");
    }

    [Fact]
    public void Applica_non_scende_sotto_zero_logica_condivisa()
    {
        // Questa sottoclasse di test serve solo a verificare ScontoBase.Applica,
        // indipendentemente da come hai scritto ScontoFisso o ScontoPercentuale.
        var sconto = new ScontoCheRestituisceNegativo();
        Prezzo risultato = default;
        Verifica.Implementato(() => risultato = sconto.Applica(new Prezzo(30m, "EUR")), "ScontoBase.Applica", Traccia);

        Assert.Equal(0m, risultato.Importo);
        Assert.Equal("EUR", risultato.Valuta);
    }

    [Fact]
    public void ScontoFisso_oltre_il_subtotale_diventa_zero()
    {
        var sconto = new ScontoFisso(50m);
        Prezzo risultato = default;
        Verifica.Implementato(() => risultato = sconto.Applica(new Prezzo(30m)), "ScontoFisso.Calcola / ScontoBase.Applica", Traccia);

        Assert.Equal(0m, risultato.Importo);
        Assert.Equal("EUR", risultato.Valuta);
    }

    /// <summary>Calcola volutamente un importo negativo: ci deve pensare Applica a mettere il tetto a zero.</summary>
    private sealed class ScontoCheRestituisceNegativo : ScontoBase
    {
        protected override Prezzo Calcola(Prezzo subtotale) => new(-10m, subtotale.Valuta);
    }
}
