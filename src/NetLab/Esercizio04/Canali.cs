using NetLab.Esercizio03;

namespace NetLab.Esercizio04;

// Tre implementazioni "finte" (non inviano nulla) di INotificatore, per la parte B e la parte D.
// Sono senza stato: possono essere Transient o Singleton. Solo da leggere.

public sealed class NotificatoreEmail : INotificatore
{
    public void Notifica(string destinatario, string messaggio) { /* qui, in produzione, partirebbe una email */ }
}

public sealed class NotificatoreSms : INotificatore
{
    public void Notifica(string destinatario, string messaggio) { /* qui partirebbe un SMS */ }
}

public sealed class NotificatorePush : INotificatore
{
    public void Notifica(string destinatario, string messaggio) { /* qui partirebbe una notifica push */ }
}

/// <summary>
/// Avvisa su TUTTI i canali registrati: chiede <c>IEnumerable&lt;INotificatore&gt;</c> e li scorre.
/// Aggiungere un canale = aggiungere una registrazione, questa classe non cambia (Open/Closed).
/// </summary>
public sealed class AvvisoMultiplo
{
    private readonly IEnumerable<INotificatore> _canali;

    public AvvisoMultiplo(IEnumerable<INotificatore> canali) => _canali = canali;

    public void Avvisa(string destinatario, string messaggio)
    {
        foreach (var canale in _canali)
            canale.Notifica(destinatario, messaggio);
    }
}
