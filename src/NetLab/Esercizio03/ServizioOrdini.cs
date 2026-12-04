using NetLab.Dominio;

namespace NetLab.Esercizio03;

/// <summary>
/// Regola di business: confermare un ordine significa salvarlo come confermato e avvisare il cliente.
/// Dipende da astrazioni e da <see cref="TimeProvider"/>: è DIP, e le dipendenze arrivano dal costruttore (DI).
/// </summary>
public class ServizioOrdini
{
    private readonly IOrdineRepository _repo;
    private readonly INotificatore _notificatore;
    private readonly TimeProvider _orologio;

    public ServizioOrdini(IOrdineRepository repo, INotificatore notificatore, TimeProvider orologio)
    {
        _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        _notificatore = notificatore ?? throw new ArgumentNullException(nameof(notificatore));
        _orologio = orologio ?? throw new ArgumentNullException(nameof(orologio));
    }

    /// <summary>
    /// Conferma "adesso", secondo l'orologio iniettato (un servizio di sistema: non usare DateTime.Now).
    /// </summary>
    public void Conferma(int id)
    {
        // TODO Esercizio 03 – parte C.
        // Delega a Conferma(id, …) passando l'istante ottenuto da _orologio (GetUtcNow).
        throw new NotImplementedException("TODO Esercizio 03 – parte C: implementa ServizioOrdini.Conferma(int)");
    }

    /// <summary>
    /// Conferma con una data già nota al chiamante (un input: parametro, non orologio).
    /// </summary>
    /// <exception cref="InvalidOperationException">Se l'ordine non esiste.</exception>
    public void Conferma(int id, DateTimeOffset dataConferma)
    {
        // TODO Esercizio 03 – parte B.
        // 1. carica l'ordine con _repo.GetById; se manca, lancia InvalidOperationException (e non notificare)
        // 2. imposta Confermato = true e ConfermatoIl = dataConferma
        // 3. salva con _repo.Salva
        // 4. notifica l'EmailCliente con il messaggio esatto: $"Ordine {id} confermato"
        throw new NotImplementedException("TODO Esercizio 03 – parte B: implementa ServizioOrdini.Conferma(int, DateTimeOffset)");
    }
}
