using System.Diagnostics.CodeAnalysis;

namespace NetLab.Dominio;

/// <summary>
/// Prezzo di un prodotto: TIPO VALORE (struct).
/// È volutamente MUTABILE, per poter osservare la copia nell'esercizio 01.
/// In un esercizio successivo lo renderemo immutabile (readonly record struct).
/// </summary>
// BONUS esercizio 01: fai implementare a Prezzo l'interfaccia IEquatable<Prezzo>.
public struct Prezzo: IEquatable<Prezzo>
{
    public decimal Importo { get; set; }
    public string Valuta { get; set; }

    public Prezzo(decimal importo, string valuta = "EUR")
    {
        Importo = importo;
        Valuta = valuta;
    }

    public override string ToString() => $"{Importo:0.00} {Valuta}";

    public bool Equals(Prezzo other)
    {
        return (Importo == other.Importo && Valuta == other.Valuta);
    }
}
