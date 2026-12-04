namespace NetLab.Dominio;

/// <summary>
/// Prodotto del catalogo: TIPO RIFERIMENTO (class).
/// Questo tipo verrà riusato e arricchito negli esercizi successivi.
/// </summary>
public class Prodotto
{
    public string Codice { get; set; } = "";
    public string Nome { get; set; } = "";

    /// <summary>Struct dentro una class: i dati di Prezzo vivono DENTRO l'oggetto, sull'heap.</summary>
    public Prezzo Prezzo { get; set; }

    /// <summary>Lista (tipo riferimento) dentro una class: serve a rendere interessante la deep copy.</summary>
    public List<string> Etichette { get; set; } = new();

    /// <summary>
    /// Restituisce una copia PROFONDA del prodotto: un nuovo Prodotto,
    /// con una NUOVA lista Etichette (stessi valori, oggetto diverso).
    /// </summary>
    public Prodotto Clona()
    {
        // TODO Esercizio 01 (parte C): implementa la deep copy di un singolo prodotto.
        // Domanda guida: Prezzo va "clonato" esplicitamente? E Codice/Nome (string)?
        List<string> etichette = new List<string>();
        etichette.AddRange(
            Etichette.Select(a => a)
            );
        Prezzo prezzo = new Prezzo(Prezzo.Importo, Prezzo.Valuta);
        return new Prodotto
        {
            Codice = Codice,
            Etichette = etichette,
            Nome = Nome,
            Prezzo = prezzo
        };
        //throw new NotImplementedException("TODO Esercizio 01 – parte C: implementa Prodotto.Clona()");
    }

    public override string ToString() => $"{Codice} {Nome} ({Prezzo})";
}
