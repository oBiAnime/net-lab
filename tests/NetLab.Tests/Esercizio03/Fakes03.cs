using NetLab.Dominio;
using NetLab.Esercizio03;

namespace NetLab.Tests.Esercizio03;

/// <summary>Fake: repository in memoria, già pronto per i test delle parti B e C.</summary>
public sealed class RepositoryInMemoria : IOrdineRepository
{
    private readonly Dictionary<int, Ordine> _ordini = new();
    public int Salvataggi { get; private set; }

    public void Aggiungi(Ordine ordine) => _ordini[ordine.Id] = ordine;

    public Ordine? GetById(int id) => _ordini.TryGetValue(id, out var o) ? o : null;

    public void Salva(Ordine ordine)
    {
        _ordini[ordine.Id] = ordine;
        Salvataggi++;
    }
}

/// <summary>Spy: registra le notifiche, senza inviare nulla.</summary>
public sealed class NotificatoreSpia : INotificatore
{
    public List<(string Destinatario, string Messaggio)> Invii { get; } = new();

    public void Notifica(string destinatario, string messaggio) =>
        Invii.Add((destinatario, messaggio));
}
