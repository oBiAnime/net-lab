using ColloquioNetLab.Dominio;
using ColloquioNetLab.Esercizio01;
using ColloquioNetLab.Tests.Infrastruttura;

namespace ColloquioNetLab.Tests.Esercizio01;

/// <summary>Parte C: alias, shallow copy e deep copy di una List&lt;T&gt;.</summary>
public class C_CopieListeTests
{
    private static List<Prodotto> CatalogoDiProva() => new()
    {
        new() { Codice = "P01", Nome = "Penna",  Prezzo = new(1.50m), Etichette = { "cancelleria" } },
        new() { Codice = "P02", Nome = "Quaderno", Prezzo = new(3.20m), Etichette = { "cancelleria", "carta" } },
    };

    [Fact]
    public void Alias_non_e_una_copia()
    {
        // Test già verde: è il "clone" sbagliato.
        var originale = CatalogoDiProva();
        var copia = CopieListe.Alias(originale);

        copia.Add(new Prodotto { Codice = "P03", Nome = "Gomma" });

        Assert.Same(originale, copia);
        Assert.Equal(3, originale.Count);
    }

    [Fact]
    public void Shallow_crea_una_nuova_lista_con_gli_stessi_oggetti()
    {
        var originale = CatalogoDiProva();
        List<Prodotto> copia = null!;
        Verifica.Implementato(() => copia = CopieListe.CopiaShallow(originale), "CopieListe.CopiaShallow");

        Assert.NotSame(originale, copia);              // liste diverse
        Assert.Equal(originale.Count, copia.Count);
        Assert.Same(originale[0], copia[0]);           // ma stessi elementi

        copia.Add(new Prodotto { Codice = "P03" });
        Assert.Equal(2, originale.Count);              // aggiungere alla copia non tocca l'originale...

        copia[0].Nome = "Penna rossa";
        Assert.Equal("Penna rossa", originale[0].Nome); // ...ma modificare un elemento sì
    }

    [Fact]
    public void Clona_crea_un_prodotto_indipendente()
    {
        var originale = CatalogoDiProva()[1];
        Prodotto clone = null!;
        Verifica.Implementato(() => clone = originale.Clona(), "Prodotto.Clona");

        Assert.NotSame(originale, clone);
        Assert.Equal(originale.Codice, clone.Codice);
        Assert.Equal(originale.Nome, clone.Nome);
        Assert.Equal(originale.Prezzo.Importo, clone.Prezzo.Importo);
        Assert.NotSame(originale.Etichette, clone.Etichette);
        Assert.Equal(originale.Etichette, clone.Etichette);

        clone.Etichette.Add("offerta");
        clone.Prezzo = new Prezzo(0.99m);
        Assert.Equal(2, originale.Etichette.Count);
        Assert.Equal(3.20m, originale.Prezzo.Importo);
    }

    [Fact]
    public void Deep_crea_nuova_lista_e_nuovi_oggetti()
    {
        var originale = CatalogoDiProva();
        List<Prodotto> copia = null!;
        Verifica.Implementato(() => copia = CopieListe.CopiaDeep(originale), "CopieListe.CopiaDeep");

        Assert.NotSame(originale, copia);
        Assert.Equal(originale.Count, copia.Count);
        for (int i = 0; i < originale.Count; i++)
        {
            Assert.NotSame(originale[i], copia[i]);
            Assert.Equal(originale[i].Codice, copia[i].Codice);
        }

        copia[0].Nome = "Penna rossa";
        copia[0].Etichette.Clear();
        Assert.Equal("Penna", originale[0].Nome);
        Assert.Single(originale[0].Etichette);
    }

    [Fact]
    public void Con_un_tipo_valore_la_shallow_copy_basta()
    {
        // Test già verde: List<Prezzo> contiene i DATI, non riferimenti.
        var originale = new List<Prezzo> { new(1m), new(2m) };
        var copia = CopieListe.CopiaPrezzi(originale);

        // copia[0].Importo = 5m;  // non compila (CS1612): l'indexer restituisce una COPIA della struct!
        var p = copia[0];
        p.Importo = 5m;
        copia[0] = p;              // per cambiare un elemento struct devi riassegnarlo

        Assert.Equal(5m, copia[0].Importo);
        Assert.Equal(1m, originale[0].Importo);
    }
}
