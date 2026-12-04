using NetLab.Esercizio02;
using NetLab.Tests.Infrastruttura;
using P = NetLab.Esercizio02.Previsioni02;

namespace NetLab.Tests.Esercizio02;

/// <summary>Parte A: le previsioni vengono confrontate con l'esecuzione reale degli snippet.</summary>
public class A_PrevisioniTests
{
    [Fact]
    public void A1_OverrideTramiteRiferimentoBase() =>
        Verifica.Previsione(P.A1_OverrideTramiteRiferimentoBase, Snippets02.A1_OverrideTramiteRiferimentoBase(),
            "A1", "Etichetta è virtual e in VoceInOfferta c'è override: conta il tipo a runtime o quello dichiarato?",
            Verifica.Previsioni02);

    [Fact]
    public void A2_NewTramiteRiferimentoBase() =>
        Verifica.Previsione(P.A2_NewTramiteRiferimentoBase, Snippets02.A2_NewTramiteRiferimentoBase(),
            "A2", "Codice non è virtual: new lo nasconde. Con un riferimento Voce, quale metodo viene scelto in compilazione?",
            Verifica.Previsioni02);

    [Fact]
    public void A3_NewTramiteRiferimentoDerivato() =>
        Verifica.Previsione(P.A3_NewTramiteRiferimentoDerivato, Snippets02.A3_NewTramiteRiferimentoDerivato(),
            "A3", "Ora il riferimento è VoceInOfferta: new viene visto dal compilatore?",
            Verifica.Previsioni02);

    [Fact]
    public void A4_MetodoBaseChiamaOverride() =>
        Verifica.Previsione(P.A4_MetodoBaseChiamaOverride, Snippets02.A4_MetodoBaseChiamaOverride(),
            "A4", "Riepilogo sta nella base e chiama Etichetta(). Etichetta è virtual: parte l'override della derivata?",
            Verifica.Previsioni02);

    [Fact]
    public void A5_NewSuVirtualeTramiteBase() =>
        Verifica.Previsione(P.A5_NewSuVirtualeTramiteBase, Snippets02.A5_NewSuVirtualeTramiteBase(),
            "A5", "VoceEsaurita usa new su un metodo virtual, e il riferimento è di tipo Voce. new sostituisce la catena virtuale?",
            Verifica.Previsioni02);

    [Fact]
    public void A6_MetodoBaseChiamaNewSuVirtuale() =>
        Verifica.Previsione(P.A6_MetodoBaseChiamaNewSuVirtuale, Snippets02.A6_MetodoBaseChiamaNewSuVirtuale(),
            "A6", "Riepilogo chiama Etichetta() dalla base. VoceEsaurita ha nascosto Etichetta con new, non con override. Quale versione parte?",
            Verifica.Previsioni02);
}
