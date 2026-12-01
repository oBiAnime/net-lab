using Xunit.Sdk;

namespace ColloquioNetLab.Tests.Infrastruttura;

/// <summary>Helper che produce messaggi di errore "didattici" in italiano.</summary>
public static class Verifica
{
    public static void Previsione<T>(T? previsto, T reale, string nome, string suggerimento)
    {
        bool nonCompilata = previsto is null
            || (previsto is int i && i == int.MinValue)
            || (previsto is decimal d && d == int.MinValue);

        if (nonCompilata)
            throw new XunitException(
                $"[{nome}] Previsione non ancora compilata: apri src/ColloquioNetLab/Esercizio01/Previsioni01.cs " +
                $"e scrivi il valore che ti aspetti, con il perché in un commento.");

        if (!EqualityComparer<T>.Default.Equals(previsto, reale))
            throw new XunitException(
                $"[{nome}] Previsione non corretta (hai scritto: {previsto}). Suggerimento: {suggerimento}");
    }

    /// <summary>Esegue l'azione e restituisce i byte allocati sull'heap dal thread corrente.</summary>
    public static long ByteAllocati(Action azione)
    {
        azione(); // riscaldamento: la prima esecuzione può includere allocazioni del JIT
        long prima = GC.GetAllocatedBytesForCurrentThread();
        azione();
        return GC.GetAllocatedBytesForCurrentThread() - prima;
    }

    public static void Implementato(Action azione, string cosa)
    {
        try { azione(); }
        catch (NotImplementedException)
        {
            throw new XunitException($"{cosa} non è ancora implementato: cerca il TODO corrispondente e leggi Esercizi/01-tipi-valore-riferimento/traccia.md");
        }
    }
}
