namespace NetLab.Dominio;

/// <summary>
/// Sconto di un importo fisso, es. <c>new ScontoFisso(5m)</c> toglie 5 dalla stessa valuta.
/// Se lo sconto è maggiore del subtotale, ci pensa <see cref="ScontoBase.Applica"/> a non scendere sotto zero.
/// È <c>sealed</c>.
/// </summary>
public sealed class ScontoFisso : ScontoBase
{
    private readonly decimal _importo;

    public ScontoFisso(decimal importo)
    {
        if (importo < 0m)
            throw new ArgumentOutOfRangeException(nameof(importo), "L'importo dello sconto non può essere negativo.");
        _importo = importo;
    }

    public decimal Importo => _importo;

    protected override Prezzo Calcola(Prezzo subtotale)
    {
        // TODO Esercizio 02 – parte C.
        // Nuovo importo = subtotale - _importo. Stessa valuta.
        // Non serve (e non devi) gestire qui il caso negativo: lo fa ScontoBase.Applica.
        throw new NotImplementedException("TODO Esercizio 02 – parte C: implementa ScontoFisso.Calcola");
    }
}
