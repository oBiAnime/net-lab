namespace NetLab.Esercizio01;

/// <summary>
/// PARTE D – Una cache generica minimale (NON thread-safe: la sistemeremo nell'esercizio sulla thread safety).
///
/// Requisiti:
/// - ogni istanza tiene i propri elementi (campo di istanza);
/// - il campo static <see cref="InserimentiTotali"/> conta TUTTI gli inserimenti fatti
///   da tutte le istanze DELLO STESSO TIPO CHIUSO (Cache&lt;int&gt; separato da Cache&lt;string&gt;).
/// </summary>
public class Cache<T>
{
    private readonly Dictionary<string, T> _elementi = new();

    /// <summary>Numero di inserimenti fatti da tutte le istanze di questo tipo chiuso.</summary>
    public static int InserimentiTotali { get; private set; }

    /// <summary>Numero di elementi presenti in QUESTA istanza.</summary>
    public int Conteggio => _elementi.Count;

    /// <summary>
    /// Inserisce (o sovrascrive) un valore e incrementa <see cref="InserimentiTotali"/>.
    /// </summary>
    public void Imposta(string chiave, T valore)
    {
        // TODO Esercizio 01 – parte D.
        //throw new NotImplementedException("TODO Esercizio 01 – parte D: implementa Cache<T>.Imposta");
        _elementi[chiave] = valore;
        InserimentiTotali++;
    }

    /// <summary>Restituisce true e il valore se la chiave è presente.</summary>
    public bool ProvaOttenere(string chiave, out T? valore)
    {
        // TODO Esercizio 01 – parte D.
        //throw new NotImplementedException("TODO Esercizio 01 – parte D: implementa Cache<T>.ProvaOttenere");
        return _elementi.TryGetValue(chiave, out valore);
    }

    /// <summary>Solo per i test: azzera il contatore static di questo tipo chiuso.</summary>
    public static void AzzeraContatore() => InserimentiTotali = 0;
}
