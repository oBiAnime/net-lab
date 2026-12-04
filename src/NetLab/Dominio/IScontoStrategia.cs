namespace NetLab.Dominio;

/// <summary>
/// Contratto di una strategia di sconto. Il carrello dipende da questa interfaccia,
/// non da una classe concreta: si può sostituire lo sconto senza toccare <see cref="Carrello"/>.
/// </summary>
public interface IScontoStrategia
{
    /// <summary>Restituisce il nuovo prezzo a partire dal subtotale. Non deve essere negativo.</summary>
    Prezzo Applica(Prezzo subtotale);
}
