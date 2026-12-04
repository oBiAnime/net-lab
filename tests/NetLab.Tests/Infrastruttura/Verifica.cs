using Xunit.Sdk;

namespace NetLab.Tests.Infrastruttura;

/// <summary>Helper che produce messaggi di errore "didattici" in italiano.</summary>
public static class Verifica
{
    public const string Traccia01 = "Esercizi/01-tipi-valore-riferimento/traccia.md";
    public const string Traccia02 = "Esercizi/02-pilastri-oop-abstract-interface/traccia.md";
    public const string Traccia03 = "Esercizi/03-accoppiamento-dip/traccia.md";
    public const string Traccia04 = "Esercizi/04-di-lifetimes-captive/traccia.md";
    public const string Previsioni01 = "src/NetLab/Esercizio01/Previsioni01.cs";
    public const string Previsioni02 = "src/NetLab/Esercizio02/Previsioni02.cs";
    public const string Previsioni03 = "src/NetLab/Esercizio03/Previsioni03.cs";
    public const string Previsioni04 = "src/NetLab/Esercizio04/Previsioni04.cs";

    public static void Previsione<T>(
        T? previsto,
        T reale,
        string nome,
        string suggerimento,
        string filePrevisioni = Previsioni01)
    {
        bool nonCompilata = previsto is null
            || (previsto is int i && i == int.MinValue)
            || (previsto is decimal d && d == int.MinValue);

        if (nonCompilata)
            throw new XunitException(
                $"[{nome}] Previsione non ancora compilata: apri {filePrevisioni} " +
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

    public static void Implementato(Action azione, string cosa, string traccia = Traccia01)
    {
        try { azione(); }
        catch (NotImplementedException)
        {
            throw new XunitException($"{cosa} non è ancora implementato: cerca il TODO corrispondente e leggi {traccia}");
        }
    }

    /// <summary>
    /// Esegue l'azione. Se lancia <see cref="NotImplementedException"/>, il test fallisce con un messaggio didattico.
    /// Altrimenti restituisce l'eventuale eccezione (null se l'azione è andata a buon fine).
    /// Utile quando il test si aspetta un'eccezione di dominio (es. quantità negativa).
    /// </summary>
    public static Exception? Esegui(Action azione, string cosa, string traccia)
    {
        try
        {
            azione();
            return null;
        }
        catch (NotImplementedException)
        {
            throw new XunitException($"{cosa} non è ancora implementato: cerca il TODO corrispondente e leggi {traccia}");
        }
        catch (Exception ex)
        {
            return ex;
        }
    }
}
