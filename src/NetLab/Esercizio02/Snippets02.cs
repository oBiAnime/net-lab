namespace NetLab.Esercizio02;

/// <summary>
/// PARTE A – Snippet da LEGGERE (non modificare!).
/// Per ognuno scrivi in Previsioni02.cs il valore che ti aspetti PRIMA di lanciare i test.
/// Queste classi sono solo un esempio didattico (non fanno parte del dominio catalogo).
/// </summary>
public static class Snippets02
{
    // A1 – override, chiamato attraverso un riferimento al tipo BASE
    public static string A1_OverrideTramiteRiferimentoBase()
    {
        Voce v = new VoceInOfferta();
        return v.Etichetta();
    }

    // A2 – new (hiding), chiamato attraverso un riferimento al tipo BASE
    public static string A2_NewTramiteRiferimentoBase()
    {
        Voce v = new VoceInOfferta();
        return v.Codice();
    }

    // A3 – new (hiding), chiamato attraverso un riferimento al tipo DERIVATO
    public static string A3_NewTramiteRiferimentoDerivato()
    {
        VoceInOfferta v = new VoceInOfferta();
        return v.Codice();
    }

    // A4 – un metodo della BASE chiama un metodo virtual: parte l'override?
    public static string A4_MetodoBaseChiamaOverride()
    {
        Voce v = new VoceInOfferta();
        return v.Riepilogo();
    }

    // A5 – new su un metodo virtual, chiamato attraverso un riferimento al tipo BASE
    public static string A5_NewSuVirtualeTramiteBase()
    {
        Voce v = new VoceEsaurita();
        return v.Etichetta();
    }

    // A6 – un metodo della BASE chiama Etichetta: con new parte la versione nascosta?
    public static string A6_MetodoBaseChiamaNewSuVirtuale()
    {
        Voce v = new VoceEsaurita();
        return v.Riepilogo();
    }
}

public class Voce
{
    public virtual string Etichetta() => "voce";
    public string Codice() => "STD";

    public string Riepilogo() => "Tipo: " + Etichetta();
}

public class VoceInOfferta : Voce
{
    public override string Etichetta() => "offerta";
    public new string Codice() => "OFF";
}

/// <summary>
/// Nasconde Etichetta con <c>new</c> invece di farne l'override.
/// È la trappola da colloquio: la catena virtuale della base NON viene sostituita.
/// </summary>
public class VoceEsaurita : Voce
{
    public new string Etichetta() => "esaurita";
}
