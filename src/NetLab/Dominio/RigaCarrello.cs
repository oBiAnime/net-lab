namespace NetLab.Dominio;

/// <summary>
/// Una riga del carrello: un prodotto e la sua quantità.
/// La quantità si modifica solo attraverso il <see cref="Carrello"/> (incapsulamento).
/// </summary>
public class RigaCarrello
{
    public Prodotto Prodotto { get; }
    public int Quantita { get; private set; }

    internal RigaCarrello(Prodotto prodotto, int quantita)
    {
        Prodotto = prodotto;
        Quantita = quantita;
    }

    internal void AggiungiQuantita(int quantita) => Quantita += quantita;

    internal void TogliQuantita(int quantita) => Quantita -= quantita;
}
