namespace NetLab.Dominio;

/// <summary>
/// Sconto percentuale, es. <c>new ScontoPercentuale(10)</c> toglie il 10%.
/// È <c>sealed</c>: la strategia è completa, non si prevede una ulteriore specializzazione.
/// </summary>
public sealed class ScontoPercentuale : ScontoBase
{
    private readonly decimal _percentuale;

    public ScontoPercentuale(decimal percentuale)
    {
        if (percentuale < 0m || percentuale > 100m)
            throw new ArgumentOutOfRangeException(nameof(percentuale), "La percentuale deve essere tra 0 e 100.");
        _percentuale = percentuale;
    }

    public decimal Percentuale => _percentuale;

    protected override Prezzo Calcola(Prezzo subtotale)
    {
        // TODO Esercizio 02 – parte C.
        // Nuovo importo = subtotale * (1 - percentuale/100). Stessa valuta.
        throw new NotImplementedException("TODO Esercizio 02 – parte C: implementa ScontoPercentuale.Calcola");
    }
}
