namespace NetLab.Dominio;

/// <summary>
/// Nessuno sconto: restituisce il subtotale così com'è.
/// Implementa l'interfaccia DIRETTAMENTE, senza passare da <see cref="ScontoBase"/>:
/// un'interfaccia si può soddisfare in più modi, la classe astratta è solo un aiuto quando c'è logica condivisa.
/// </summary>
public sealed class ScontoNullo : IScontoStrategia
{
    public Prezzo Applica(Prezzo subtotale) => subtotale;
}
