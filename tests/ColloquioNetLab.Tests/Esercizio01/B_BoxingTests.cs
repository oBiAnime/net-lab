using ColloquioNetLab.Esercizio01;
using ColloquioNetLab.Tests.Infrastruttura;

namespace ColloquioNetLab.Tests.Esercizio01;

/// <summary>Parte B: sommare senza boxing.</summary>
public class B_BoxingTests
{
    private static readonly List<int> Numeri = Enumerable.Range(1, 1_000).ToList();

    [Fact]
    public void ArrayList_alloca_perche_fa_boxing()
    {
        // Test già verde: dimostra che la versione con ArrayList alloca (un involucro per ogni int).
        long byteAllocati = Verifica.ByteAllocati(() => Statistiche.SommaConArrayList(Numeri));
        Assert.True(byteAllocati > 1_000 * 24, $"Attesi almeno 24.000 byte di boxing, misurati {byteAllocati}.");
    }

    [Fact]
    public void SommaSenzaBoxing_restituisce_la_somma_corretta()
    {
        Verifica.Implementato(() => Statistiche.SommaSenzaBoxing(Numeri), "Statistiche.SommaSenzaBoxing");
        Assert.Equal(500_500, Statistiche.SommaSenzaBoxing(Numeri));
    }

    [Fact]
    public void SommaSenzaBoxing_non_alloca_nulla_sull_heap()
    {
        Verifica.Implementato(() => Statistiche.SommaSenzaBoxing(Numeri), "Statistiche.SommaSenzaBoxing");
        long byteAllocati = Verifica.ByteAllocati(() => Statistiche.SommaSenzaBoxing(Numeri));
        Assert.True(byteAllocati == 0,
            $"SommaSenzaBoxing ha allocato {byteAllocati} byte. Stai usando object, ArrayList, un'interfaccia o una lambda?");
    }
}
