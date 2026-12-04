using NetLab.Dominio;
using NetLab.Tests.Infrastruttura;

namespace NetLab.Tests.Esercizio02;

/// <summary>Parte B: incapsulamento e invariante "la quantità non scende sotto zero".</summary>
public class B_CarrelloTests
{
    private const string Traccia = Verifica.Traccia02;

    private static Prodotto Penna(decimal prezzo = 1.50m) =>
        new() { Codice = "P01", Nome = "Penna", Prezzo = new Prezzo(prezzo) };

    private static Prodotto Quaderno(decimal prezzo = 3.20m) =>
        new() { Codice = "P02", Nome = "Quaderno", Prezzo = new Prezzo(prezzo) };

    [Fact]
    public void Carrello_vuoto_ha_subtotale_zero_e_nessuna_riga()
    {
        // Test già verde: costruttore, Righe e Subtotale sono già implementati.
        var carrello = new Carrello();
        Assert.Empty(carrello.Righe);
        Assert.Equal(0m, carrello.Subtotale().Importo);
        Assert.Equal("EUR", carrello.Subtotale().Valuta);
        Assert.IsAssignableFrom<IReadOnlyList<RigaCarrello>>(carrello.Righe);
        Assert.False(carrello.Righe is List<RigaCarrello>,
            "Righe deve essere una vista in sola lettura, non la List interna (altrimenti chiunque potrebbe fare Add/Clear e rompere l'invariante).");
    }

    [Fact]
    public void Aggiungi_inserisce_una_riga()
    {
        var carrello = new Carrello();
        Verifica.Implementato(() => carrello.Aggiungi(Penna(), 3), "Carrello.Aggiungi", Traccia);

        Assert.Single(carrello.Righe);
        Assert.Equal("P01", carrello.Righe[0].Prodotto.Codice);
        Assert.Equal(3, carrello.Righe[0].Quantita);
        Assert.Equal(4.50m, carrello.Subtotale().Importo);
    }

    [Fact]
    public void Aggiungi_dello_stesso_codice_accumula()
    {
        var carrello = new Carrello();
        Verifica.Implementato(() => carrello.Aggiungi(Penna(), 2), "Carrello.Aggiungi", Traccia);
        carrello.Aggiungi(Penna(1.50m), 3);

        Assert.Single(carrello.Righe);
        Assert.Equal(5, carrello.Righe[0].Quantita);
    }

    [Fact]
    public void Aggiungi_di_prodotti_diversi_crea_righe_distinte()
    {
        var carrello = new Carrello();
        Verifica.Implementato(() =>
        {
            carrello.Aggiungi(Penna(), 1);
            carrello.Aggiungi(Quaderno(), 2);
        }, "Carrello.Aggiungi", Traccia);

        Assert.Equal(2, carrello.Righe.Count);
        Assert.Equal(1, carrello.Righe[0].Quantita);
        Assert.Equal(2, carrello.Righe[1].Quantita);
        Assert.Equal(1.50m + 6.40m, carrello.Subtotale().Importo);
    }

    [Fact]
    public void Aggiungi_rifiuta_quantita_non_positiva_e_prodotto_nullo()
    {
        var carrello = new Carrello();
        var exZero = Verifica.Esegui(() => carrello.Aggiungi(Penna(), 0), "Carrello.Aggiungi", Traccia);
        var exNegativa = Verifica.Esegui(() => carrello.Aggiungi(Penna(), -1), "Carrello.Aggiungi", Traccia);
        var exNull = Verifica.Esegui(() => carrello.Aggiungi(null!, 1), "Carrello.Aggiungi", Traccia);

        Assert.IsType<ArgumentOutOfRangeException>(exZero);
        Assert.IsType<ArgumentOutOfRangeException>(exNegativa);
        Assert.IsType<ArgumentNullException>(exNull);
        Assert.Empty(carrello.Righe);
    }

    [Fact]
    public void Rimuovi_diminuisce_e_cancella_la_riga_quando_arriva_a_zero()
    {
        var carrello = new Carrello();
        Verifica.Implementato(() => carrello.Aggiungi(Penna(), 3), "Carrello.Aggiungi", Traccia);
        Verifica.Implementato(() => carrello.Rimuovi("P01", 1), "Carrello.Rimuovi", Traccia);

        Assert.Single(carrello.Righe);
        Assert.Equal(2, carrello.Righe[0].Quantita);

        carrello.Rimuovi("P01", 2);
        Assert.Empty(carrello.Righe);
    }

    [Fact]
    public void Rimuovi_oltre_la_quantita_presente_lancia_e_non_modifica()
    {
        var carrello = new Carrello();
        Verifica.Implementato(() => carrello.Aggiungi(Penna(), 2), "Carrello.Aggiungi", Traccia);

        var exTroppi = Verifica.Esegui(() => carrello.Rimuovi("P01", 5), "Carrello.Rimuovi", Traccia);
        var exAssente = Verifica.Esegui(() => carrello.Rimuovi("P99", 1), "Carrello.Rimuovi", Traccia);
        var exZero = Verifica.Esegui(() => carrello.Rimuovi("P01", 0), "Carrello.Rimuovi", Traccia);
        var exVuoto = Verifica.Esegui(() => carrello.Rimuovi(" ", 1), "Carrello.Rimuovi", Traccia);

        Assert.IsType<InvalidOperationException>(exTroppi);
        Assert.IsType<InvalidOperationException>(exAssente);
        Assert.IsType<ArgumentOutOfRangeException>(exZero);
        Assert.IsType<ArgumentException>(exVuoto);

        // Invariante: dopo l'errore la quantità è ancora 2, non è diventata negativa né è stata toccata.
        Assert.Single(carrello.Righe);
        Assert.Equal(2, carrello.Righe[0].Quantita);
    }
}
