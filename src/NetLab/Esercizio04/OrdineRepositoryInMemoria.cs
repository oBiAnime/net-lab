using System.Collections.Concurrent;
using NetLab.Dominio;
using NetLab.Esercizio03;

namespace NetLab.Esercizio04;

/// <summary>
/// Implementazione "di infrastruttura" di <see cref="IOrdineRepository"/>: un dizionario in memoria.
/// È già thread-safe (ConcurrentDictionary), quindi può vivere come Singleton.
/// Solo da leggere.
/// </summary>
public sealed class OrdineRepositoryInMemoria : IOrdineRepository
{
    private readonly ConcurrentDictionary<int, Ordine> _ordini = new();

    public void Aggiungi(Ordine ordine) => _ordini[ordine.Id] = ordine;

    public Ordine? GetById(int id) => _ordini.TryGetValue(id, out var o) ? o : null;

    public void Salva(Ordine ordine) => _ordini[ordine.Id] = ordine;
}
