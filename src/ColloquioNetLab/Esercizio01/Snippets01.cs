using ColloquioNetLab.Dominio;

namespace ColloquioNetLab.Esercizio01;

/// <summary>
/// PARTE A – Snippet da LEGGERE (non modificare!).
/// Per ognuno scrivi in Previsioni01.cs il valore che ti aspetti PRIMA di lanciare i test.
/// I test eseguono davvero lo snippet e confrontano il risultato con la tua previsione.
/// </summary>
public static class Snippets01
{
    // A1 – Assegnazione di una struct
    public static decimal A1_StructAssegnata()
    {
        Prezzo a = new(10m);
        Prezzo b = a;
        b.Importo = 99m;
        return a.Importo;
    }

    // A2 – Assegnazione di una class
    public static string A2_ClassAssegnata()
    {
        var p1 = new Prodotto { Codice = "P01", Nome = "Penna" };
        var p2 = p1;
        p2.Nome = "Matita";
        return p1.Nome;
    }

    // A3 – Struct passata a un metodo (per valore)
    public static decimal A3_StructPassataAMetodo()
    {
        Prezzo prezzo = new(10m);
        Raddoppia(prezzo);
        return prezzo.Importo;
    }

    // A4 – Struct passata a un metodo con ref
    public static decimal A4_StructPassataConRef()
    {
        Prezzo prezzo = new(10m);
        RaddoppiaRef(ref prezzo);
        return prezzo.Importo;
    }

    // A5 – Class passata a un metodo che MODIFICA l'oggetto
    public static string A5_ClassModificataNelMetodo()
    {
        var p = new Prodotto { Codice = "P01", Nome = "Penna" };
        Rinomina(p);
        return p.Nome;
    }

    // A6 – Class passata a un metodo che RIASSEGNA il parametro (trappola da colloquio!)
    public static string A6_ClassRiassegnataNelMetodo()
    {
        var p = new Prodotto { Codice = "P01", Nome = "Penna" };
        Sostituisci(p);
        return p.Nome;
    }

    // A7 – Struct letta da una PROPRIETÀ di una class (trappola da colloquio!)
    public static decimal A7_StructLettaDaProprieta()
    {
        var p = new Prodotto { Codice = "P01", Nome = "Penna", Prezzo = new Prezzo(10m) };
        Prezzo prezzo = p.Prezzo;
        prezzo.Importo = 99m;
        return p.Prezzo.Importo;
    }

    // A8 – Array (tipo riferimento) di int (tipo valore)
    public static int A8_ArrayAlias()
    {
        int[] a = { 1, 2, 3 };
        int[] b = a;
        b[0] = 9;
        int n = a[0];
        n = 100;
        return a[0];
    }

    // A9 – Quanti BOXING avvengono in questo metodo? (il test li conta misurando le allocazioni)
    public static int A9_SnippetBoxing()
    {
        int n = 5;
        object a = n;
        object b = n;
        IComparable<int> c = n;
        int m = (int)a;
        long l = n;
        GC.KeepAlive(b);
        GC.KeepAlive(c);
        return (int)l + m;
    }

    // A10 – Campo static in una classe generica
    public static int A10_StaticPerTipoChiuso()
    {
        Contatore<int>.Valore = 0;
        Contatore<string>.Valore = 0;

        Contatore<int>.Valore++;
        Contatore<int>.Valore++;
        Contatore<string>.Valore++;

        return Contatore<int>.Valore;
    }

    // ---- metodi di supporto degli snippet ----
    private static void Raddoppia(Prezzo p) => p.Importo *= 2;
    private static void RaddoppiaRef(ref Prezzo p) => p.Importo *= 2;
    private static void Rinomina(Prodotto p) => p.Nome = "Matita";
    private static void Sostituisci(Prodotto p) => p = new Prodotto { Codice = "P02", Nome = "Gomma" };
}

/// <summary>Classe generica minima usata dallo snippet A10.</summary>
public static class Contatore<T>
{
    public static int Valore;
}
