using NetLab.Dominio;

namespace NetLab.Esercizio01;

/// <summary>
/// PARTE C – "Clonare" una lista: alias, shallow copy, deep copy.
/// </summary>
public static class CopieListe
{
    /// <summary>
    /// ALIAS: non è una copia. Restituisce lo stesso oggetto lista.
    /// Già implementato: è l'errore classico di chi pensa di aver "clonato".
    /// </summary>
    public static List<Prodotto> Alias(List<Prodotto> originale) => originale;

    /// <summary>
    /// SHALLOW COPY: una NUOVA lista che contiene GLI STESSI oggetti Prodotto.
    /// </summary>
    public static List<Prodotto> CopiaShallow(List<Prodotto> originale)
    {
        // TODO Esercizio 01 – parte C.
        List<Prodotto> copia = new List<Prodotto>();
        copia.AddRange(
            originale.Select(a=>a)
            //originale.Select(a => new Prodotto() { 
            //    Codice = a.Codice,
            //    Etichette = a.Etichette,
            //    Nome = a.Nome,
            //    Prezzo = a.Prezzo
            //})
            );
        return copia;
        //throw new NotImplementedException("TODO Esercizio 01 – parte C: implementa CopieListe.CopiaShallow");
    }

    /// <summary>
    /// DEEP COPY: una NUOVA lista con NUOVI oggetti Prodotto (usa Prodotto.Clona()).
    /// Modificare la copia non deve toccare in alcun modo l'originale.
    /// </summary>
    public static List<Prodotto> CopiaDeep(List<Prodotto> originale)
    {

        // TODO Esercizio 01 – parte C.

        List<Prodotto> copia = new List<Prodotto>();
        copia.AddRange(
            originale.Select(a => a.Clona())
            );
        return copia;
        //throw new NotImplementedException("TODO Esercizio 01 – parte C: implementa CopieListe.CopiaDeep");
    }

    /// <summary>
    /// Con un tipo valore la shallow copy basta: gli elementi vengono copiati per valore.
    /// Già implementato, guardalo nel test e chiediti perché funziona.
    /// </summary>
    public static List<Prezzo> CopiaPrezzi(List<Prezzo> originale) => new(originale);
}
