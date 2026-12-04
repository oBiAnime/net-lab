using NetLab.Dominio;
using NetLab.Tests.Infrastruttura;

namespace NetLab.Tests.Esercizio02;

/// <summary>Parte C: interfaccia IScontoStrategia composta nel carrello.</summary>
public class C_ScontoComposizioneTests
{
    private const string Traccia = Verifica.Traccia02;

    private static Prodotto Penna(decimal prezzo) =>
        new() { Codice = "P01", Nome = "Penna", Prezzo = new Prezzo(prezzo) };

    [Fact]
    public void ScontoNullo_lascia_il_prezzo_invariato()
    {
        // Test già verde: ScontoNullo è già implementato (implementa l'interfaccia direttamente).
        var prezzo = new Prezzo(20m);
        var risultato = new ScontoNullo().Applica(prezzo);
        Assert.Equal(20m, risultato.Importo);
        Assert.Equal("EUR", risultato.Valuta);
    }

    [Fact]
    public void ScontoPercentuale_applica_la_percentuale()
    {
        var sconto = new ScontoPercentuale(10m);
        Prezzo risultato = default;
        Verifica.Implementato(() => risultato = sconto.Applica(new Prezzo(100m)), "ScontoPercentuale.Calcola / ScontoBase.Applica", Traccia);

        Assert.Equal(90m, risultato.Importo);
        Assert.Equal("EUR", risultato.Valuta);
    }

    [Fact]
    public void ScontoFisso_sottrae_importo()
    {
        var sconto = new ScontoFisso(7m);
        Prezzo risultato = default;
        Verifica.Implementato(() => risultato = sconto.Applica(new Prezzo(20m)), "ScontoFisso.Calcola / ScontoBase.Applica", Traccia);

        Assert.Equal(13m, risultato.Importo);
        Assert.Equal("EUR", risultato.Valuta);
    }

    [Fact]
    public void Carrello_usa_lo_sconto_per_il_totale()
    {
        // Composizione: il carrello HA uno sconto (passato al costruttore), non lo è.
        var carrello = new Carrello(new ScontoPercentuale(10m));
        Verifica.Implementato(() => carrello.Aggiungi(Penna(10m), 2), "Carrello.Aggiungi", Traccia);
        Verifica.Implementato(() => carrello.Totale(), "ScontoPercentuale.Calcola / ScontoBase.Applica", Traccia);

        Assert.Equal(20m, carrello.Subtotale().Importo);
        Assert.Equal(18m, carrello.Totale().Importo);
    }

    [Fact]
    public void ImpostaSconto_cambia_la_strategia_a_runtime()
    {
        var carrello = new Carrello(); // di default ScontoNullo
        Verifica.Implementato(() => carrello.Aggiungi(Penna(10m), 2), "Carrello.Aggiungi", Traccia);
        Assert.Equal(20m, carrello.Totale().Importo);

        carrello.ImpostaSconto(new ScontoFisso(5m));
        Verifica.Implementato(() => carrello.Totale(), "ScontoFisso.Calcola / ScontoBase.Applica", Traccia);
        Assert.Equal(15m, carrello.Totale().Importo);
    }
}
