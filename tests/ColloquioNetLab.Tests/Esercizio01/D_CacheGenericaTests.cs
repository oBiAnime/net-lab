using ColloquioNetLab.Esercizio01;
using ColloquioNetLab.Tests.Infrastruttura;

namespace ColloquioNetLab.Tests.Esercizio01;

/// <summary>
/// Parte D: Cache&lt;T&gt; con campo static per tipo chiuso.
/// Tutti i test che toccano Cache&lt;T&gt; stanno in questa classe, così xUnit li esegue in sequenza
/// (i campi static sono condivisi: test in parallelo si pesterebbero i piedi. Ne riparleremo con la thread safety).
/// </summary>
public class D_CacheGenericaTests
{
    [Fact]
    public void Imposta_e_ProvaOttenere_funzionano()
    {
        var cache = new Cache<decimal>();
        Verifica.Implementato(() => cache.Imposta("P01", 1.50m), "Cache<T>.Imposta");
        Verifica.Implementato(() => cache.ProvaOttenere("P01", out _), "Cache<T>.ProvaOttenere");

        Assert.True(cache.ProvaOttenere("P01", out var prezzo));
        Assert.Equal(1.50m, prezzo);
        Assert.False(cache.ProvaOttenere("NON-ESISTE", out _));
        Assert.Equal(1, cache.Conteggio);
    }

    [Fact]
    public void Ogni_istanza_ha_i_suoi_elementi()
    {
        var c1 = new Cache<string>();
        var c2 = new Cache<string>();
        Verifica.Implementato(() => c1.Imposta("a", "uno"), "Cache<T>.Imposta");

        Assert.Equal(1, c1.Conteggio);
        Assert.Equal(0, c2.Conteggio);
    }

    [Fact]
    public void Il_contatore_static_e_condiviso_tra_istanze_dello_stesso_tipo_chiuso()
    {
        Cache<int>.AzzeraContatore();
        var c1 = new Cache<int>();
        var c2 = new Cache<int>();

        Verifica.Implementato(() => c1.Imposta("a", 1), "Cache<T>.Imposta");
        c2.Imposta("b", 2);
        c2.Imposta("b", 3); // sovrascrittura: conta comunque come inserimento

        Assert.Equal(3, Cache<int>.InserimentiTotali);
    }

    [Fact]
    public void Tipi_chiusi_diversi_hanno_contatori_separati()
    {
        Cache<int>.AzzeraContatore();
        Cache<string>.AzzeraContatore();
        Cache<Guid>.AzzeraContatore();

        Verifica.Implementato(() => new Cache<int>().Imposta("a", 1), "Cache<T>.Imposta");
        new Cache<int>().Imposta("b", 2);
        new Cache<string>().Imposta("c", "tre");

        Assert.Equal(2, Cache<int>.InserimentiTotali);
        Assert.Equal(1, Cache<string>.InserimentiTotali);
        Assert.Equal(0, Cache<Guid>.InserimentiTotali);
    }
}
