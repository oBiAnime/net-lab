namespace NetLab.Dominio;

/// <summary>
/// Ordine del catalogo. Questo tipo verrà riusato e arricchito negli esercizi successivi.
/// </summary>
public class Ordine
{
    public int Id { get; set; }
    public string EmailCliente { get; set; } = "";
    public bool Confermato { get; set; }
    public DateTimeOffset? ConfermatoIl { get; set; }
}
