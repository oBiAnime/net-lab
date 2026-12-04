namespace NetLab.Dominio;

/// <summary>
/// Carrello della spesa. Incapsula le righe e garantisce l'invariante:
/// la quantità di ogni riga è sempre &gt; 0 (una riga a zero viene tolta).
/// Lo sconto è COMPOSIZIONE: il carrello HA un <see cref="IScontoStrategia"/>, non lo è.
/// </summary>
public class Carrello
{
    private readonly List<RigaCarrello> _righe = new();
    private IScontoStrategia _sconto;

    public Carrello() : this(new ScontoNullo()) { }

    public Carrello(IScontoStrategia sconto)
    {
        _sconto = sconto ?? throw new ArgumentNullException(nameof(sconto));
    }

    /// <summary>
    /// Le righe sono in sola lettura: dall'esterno non si può fare Righe.Add(...)
    /// né toccare la lista interna. È un esempio già pronto di incapsulamento.
    /// </summary>
    public IReadOnlyList<RigaCarrello> Righe => _righe.AsReadOnly();

    public IScontoStrategia Sconto => _sconto;

    public void ImpostaSconto(IScontoStrategia sconto)
    {
        _sconto = sconto ?? throw new ArgumentNullException(nameof(sconto));
    }

    /// <summary>
    /// Aggiunge <paramref name="quantita"/> pezzi del prodotto.
    /// Se il prodotto (stesso <see cref="Prodotto.Codice"/>) è già nel carrello, accumula la quantità.
    /// </summary>
    /// <exception cref="ArgumentNullException">Se <paramref name="prodotto"/> è null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Se <paramref name="quantita"/> è minore o uguale a zero.</exception>
    public void Aggiungi(Prodotto prodotto, int quantita)
    {
        // TODO Esercizio 02 – parte B.
        // 1. valida prodotto e quantità
        // 2. se esiste già una riga con lo stesso Codice, usa RigaCarrello.AggiungiQuantita
        // 3. altrimenti aggiungi una nuova RigaCarrello alla lista (il costruttore è internal: ci arrivi da qui)
        throw new NotImplementedException("TODO Esercizio 02 – parte B: implementa Carrello.Aggiungi");
    }

    /// <summary>
    /// Toglie <paramref name="quantita"/> pezzi del prodotto indicato dal codice.
    /// Se la quantità della riga arriva a zero, la riga viene rimossa.
    /// Non deve MAI lasciare una quantità negativa: se si chiede più di quanto c'è, lancia e non modifica nulla.
    /// </summary>
    /// <exception cref="ArgumentException">Se <paramref name="codiceProdotto"/> è vuoto.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Se <paramref name="quantita"/> è minore o uguale a zero.</exception>
    /// <exception cref="InvalidOperationException">
    /// Se il prodotto non è nel carrello, oppure se <paramref name="quantita"/> è maggiore di quella presente.
    /// </exception>
    public void Rimuovi(string codiceProdotto, int quantita)
    {
        // TODO Esercizio 02 – parte B.
        // Importante: se la quantità richiesta è eccessiva, lancia PRIMA di toccare la riga
        // (così l'invariante resta vero anche in caso di errore).
        throw new NotImplementedException("TODO Esercizio 02 – parte B: implementa Carrello.Rimuovi");
    }

    /// <summary>Somma dei prezzi per quantità, senza sconto. Carrello vuoto: 0 EUR.</summary>
    public Prezzo Subtotale()
    {
        decimal importo = 0m;
        var valuta = "EUR";
        foreach (var riga in _righe)
        {
            importo += riga.Prodotto.Prezzo.Importo * riga.Quantita;
            valuta = riga.Prodotto.Prezzo.Valuta;
        }
        return new Prezzo(importo, valuta);
    }

    /// <summary>Subtotale dopo aver applicato la strategia di sconto.</summary>
    public Prezzo Totale() => _sconto.Applica(Subtotale());
}
