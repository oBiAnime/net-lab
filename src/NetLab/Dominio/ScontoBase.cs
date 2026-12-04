namespace NetLab.Dominio;

/// <summary>
/// Classe astratta con la logica COMUNE degli sconti: dopo il calcolo, l'importo non scende sotto zero.
/// Le derivate implementano solo <see cref="Calcola"/>.
/// </summary>
public abstract class ScontoBase : IScontoStrategia
{
    public Prezzo Applica(Prezzo subtotale)
    {
        // TODO Esercizio 02 – parte D.
        // 1. chiama Calcola(subtotale)
        // 2. se l'importo calcolato è negativo, restituisci un Prezzo a 0 nella stessa valuta del subtotale
        // 3. altrimenti restituisci il prezzo calcolato
        throw new NotImplementedException("TODO Esercizio 02 – parte D: implementa ScontoBase.Applica");
    }

    /// <summary>Calcolo specifico dello sconto, senza preoccuparsi del tetto a zero.</summary>
    protected abstract Prezzo Calcola(Prezzo subtotale);
}
