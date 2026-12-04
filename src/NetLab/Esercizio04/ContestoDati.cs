using NetLab.Dominio;
using NetLab.Esercizio03;

namespace NetLab.Esercizio04;

/// <summary>
/// Tiene il conto di quanti <see cref="ContestoDati"/> sono stati creati e distrutti.
/// È uno "strumento di misura" per i test: è un Singleton ed è già registrato. Solo da leggere.
/// </summary>
public sealed class RegistroContesti
{
    private int _creati;
    private int _distrutti;

    public int Creati => Volatile.Read(ref _creati);
    public int Distrutti => Volatile.Read(ref _distrutti);

    internal void Creato() => Interlocked.Increment(ref _creati);
    internal void Distrutto() => Interlocked.Increment(ref _distrutti);
}

/// <summary>
/// Un'"unità di lavoro" che fa il ruolo del DbContext di Entity Framework Core (EF Core, l'ORM di Microsoft:
/// Object-Relational Mapper). Come il DbContext: è Scoped, non è pensata per essere condivisa tra richieste in
/// parallelo, e va chiusa (<see cref="Dispose"/>) alla fine dell'operazione. Dopo la chiusura non si può più usare.
/// Solo da leggere.
/// </summary>
public sealed class ContestoDati : IDisposable
{
    private readonly IOrdineRepository _repo;
    private readonly RegistroContesti _registro;

    public ContestoDati(IOrdineRepository repo, RegistroContesti registro)
    {
        _repo = repo;
        _registro = registro;
        _registro.Creato();
    }

    public Guid Id { get; } = Guid.NewGuid();
    public bool Distrutto { get; private set; }

    public Ordine? Trova(int id)
    {
        ObjectDisposedException.ThrowIf(Distrutto, this);
        return _repo.GetById(id);
    }

    public void Dispose()
    {
        if (Distrutto) return;
        Distrutto = true;
        _registro.Distrutto();
    }
}
