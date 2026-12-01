using ColloquioNetLab.Esercizio01;
using ColloquioNetLab.Tests.Infrastruttura;
using P = ColloquioNetLab.Esercizio01.Previsioni01;

namespace ColloquioNetLab.Tests.Esercizio01;

/// <summary>Parte A: le previsioni vengono confrontate con l'esecuzione reale degli snippet.</summary>
public class A_PrevisioniTests
{
    [Fact]
    public void A1_StructAssegnata() => Verifica.Previsione(P.A1_StructAssegnata, Snippets01.A1_StructAssegnata(),
        "A1", "Prezzo è una struct: cosa copia l'assegnazione b = a?");

    [Fact]
    public void A2_ClassAssegnata() => Verifica.Previsione(P.A2_ClassAssegnata, Snippets01.A2_ClassAssegnata(),
        "A2", "Prodotto è una class: dopo p2 = p1 quanti oggetti esistono sull'heap?");

    [Fact]
    public void A3_StructPassataAMetodo() => Verifica.Previsione(P.A3_StructPassataAMetodo, Snippets01.A3_StructPassataAMetodo(),
        "A3", "Il metodo Raddoppia riceve l'originale o una copia?");

    [Fact]
    public void A4_StructPassataConRef() => Verifica.Previsione(P.A4_StructPassataConRef, Snippets01.A4_StructPassataConRef(),
        "A4", "Con ref il metodo riceve un alias della variabile del chiamante.");

    [Fact]
    public void A5_ClassModificataNelMetodo() => Verifica.Previsione(P.A5_ClassModificataNelMetodo, Snippets01.A5_ClassModificataNelMetodo(),
        "A5", "Il metodo riceve una copia del RIFERIMENTO: punta allo stesso oggetto?");

    [Fact]
    public void A6_ClassRiassegnataNelMetodo() => Verifica.Previsione(P.A6_ClassRiassegnataNelMetodo, Snippets01.A6_ClassRiassegnataNelMetodo(),
        "A6", "Riassegnare il parametro cambia la copia locale del riferimento, non la variabile del chiamante.");

    [Fact]
    public void A7_StructLettaDaProprieta() => Verifica.Previsione(P.A7_StructLettaDaProprieta, Snippets01.A7_StructLettaDaProprieta(),
        "A7", "Il getter di una proprietà struct restituisce il dato o una copia del dato?");

    [Fact]
    public void A8_ArrayAlias() => Verifica.Previsione(P.A8_ArrayAlias, Snippets01.A8_ArrayAlias(),
        "A8", "a e b puntano allo stesso array; n invece è una copia di un int.");

    [Fact]
    public void A9_NumeroDiBoxing()
    {
        // Calibrazione: quanti byte occupa UN int boxato su questa macchina (24 su x64).
        long unBoxing = Verifica.ByteAllocati(() => GC.KeepAlive((object)42));
        long totale = Verifica.ByteAllocati(() => Snippets01.A9_SnippetBoxing());
        int boxingMisurati = (int)(totale / unBoxing);

        Verifica.Previsione(P.A9_NumeroDiBoxing, boxingMisurati,
            "A9", "Conta solo le righe in cui un int finisce in un object o in un'interfaccia. Unboxing e conversione int→long non allocano.");
    }

    [Fact]
    public void A10_StaticPerTipoChiuso() => Verifica.Previsione(P.A10_StaticPerTipoChiuso, Snippets01.A10_StaticPerTipoChiuso(),
        "A10", "Contatore<int> e Contatore<string> sono due tipi chiusi distinti: ognuno ha il suo campo static.");
}
