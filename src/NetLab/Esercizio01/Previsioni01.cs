namespace NetLab.Esercizio01;

/// <summary>
/// PARTE A – Le tue previsioni.
/// Sostituisci DA_COMPILARE (o null) con il valore che ti aspetti, SENZA eseguire il codice.
/// Accanto, in un commento, scrivi in una riga il PERCHÉ: è la frase che diresti al colloquio.
/// </summary>
public static class Previsioni01
{
    /// <summary>Valore segnaposto: finché resta qui, il test ti ricorda di compilare la previsione.</summary>
    public const int DA_COMPILARE = int.MinValue;

    public const decimal A1_StructAssegnata = 10m;                     // perché: Prezzo è una struct, tipo valore. "a" e "b" ... // TODO argomentare meglio
    public const string? A2_ClassAssegnata = "Matita";                 // perché: Prodotto è una class, tipo riferimento. "p1" e "p2" sono due riferimenti allo stesso oggetto
    public const decimal A3_StructPassataAMetodo = 10m;                // perché: Prezzo non viene modificato dal metodo, avrebbe dovuto essere passato come ref
    public const decimal A4_StructPassataConRef = 20m;                 // perché: ...
    public const string? A5_ClassModificataNelMetodo = "Matita";       // perché: "p" è il puntatore alla classe Prodotto. nel metodo p.Nome viene modificato
    public const string? A6_ClassRiassegnataNelMetodo = "Penna";       // perché: "p" punta al nuovo oggetto creato nel metodo, ma 
    public const decimal A7_StructLettaDaProprieta = 10m;     // perché: ...
    public const int A8_ArrayAlias = 9;                     // perché: ...
    public const int A9_NumeroDiBoxing = 3;                 // perché: ...
    public const int A10_StaticPerTipoChiuso = 2;           // perché: ...
}
