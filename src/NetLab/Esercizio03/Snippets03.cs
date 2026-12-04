using NetLab.Dominio;

namespace NetLab.Esercizio03;

/// <summary>
/// PARTE A – Codice da LEGGERE (non modificare, non usare nei test del servizio nuovo).
/// È la versione accoppiata vista in sessione, più un'astrazione che perde e una catena di Demetra.
/// Scrivi in Previsioni03.cs le risposte, con il perché in un commento.
/// </summary>
public static class Snippets03
{
    // A1 – Che tipo di test è un test che chiama OrdineServiceAccoppiato.Conferma?
    // Risposta attesa: "integrazione" oppure "unit" (una parola, minuscola).
    public static string A1_Domanda =>
        "Un test che esegue OrdineServiceAccoppiato.Conferma parla con un database e un server SMTP veri. Che test è?";

    // A2 – Per passare dall'email all'SMS, cosa devo modificare?
    // Risposta attesa: "OrdineServiceAccoppiato" (il nome della classe di business).
    public static string A2_Domanda =>
        "Per notificare via SMS invece che via email, quale classe di business devo modificare?";

    // A3 – L'interfaccia IEmailSender (qui sotto) rispetta il DIP?
    // Risposta attesa: "no".
    public static string A3_Domanda =>
        "IEmailSender.InviaEmail(smtpHost, porta, destinatario, corpo) è un'astrazione fedele al DIP?";

    // A4 – Chi possiede l'astrazione, secondo il DIP?
    // Risposta attesa: "client" (oppure "servizio" / "alto livello": accettiamo 'client').
    public static string A4_Domanda =>
        "Secondo il DIP, chi decide nome e firma di INotificatore: il client o il dettaglio SMTP?";

    // A5 – Data già nota al chiamante: parametro o TimeProvider?
    // Risposta attesa: "parametro".
    public static string A5_Domanda =>
        "Se la data di conferma arriva già dalla richiesta HTTP, la metti come parametro o inietti TimeProvider?";

    // A6 – Costruttore che riceve SqlOrdineRepository: è DIP?
    // Risposta attesa: "no".
    public static string A6_Domanda =>
        "public Servizio(SqlOrdineRepository repo) è DI, ma è anche DIP?";
}

/// <summary>La versione accoppiata della sessione: solo da leggere.</summary>
public sealed class OrdineServiceAccoppiato
{
    public void Conferma(int id)
    {
        var repo = new SqlOrdineRepository("Server=.;Database=Ordini");
        var ordine = repo.GetById(id);
        ordine!.ConfermatoIl = DateTime.Now;
        repo.Salva(ordine);

        var email = new SmtpEmailSender("smtp.azienda.it");
        email.Invia(ordine.EmailCliente, "Ordine confermato", "...");
    }
}

/// <summary>Dettaglio di infrastruttura: non usare nei test del nuovo servizio.</summary>
public sealed class SqlOrdineRepository
{
    public SqlOrdineRepository(string connectionString) { }

    public Ordine? GetById(int id) =>
        throw new InvalidOperationException("Infrastruttura finta: non chiamare questo tipo nei test. Usa IOrdineRepository.");

    public void Salva(Ordine ordine) =>
        throw new InvalidOperationException("Infrastruttura finta: non chiamare questo tipo nei test. Usa IOrdineRepository.");
}

/// <summary>Dettaglio di infrastruttura: non usare nei test del nuovo servizio.</summary>
public sealed class SmtpEmailSender
{
    public SmtpEmailSender(string smtpHost) { }

    public void Invia(string a, string oggetto, string corpo) =>
        throw new InvalidOperationException("Infrastruttura finta: non chiamare questo tipo nei test. Usa INotificatore.");
}

/// <summary>Astrazione che perde: la firma obbliga a conoscere SMTP. Solo da leggere (parte A3).</summary>
public interface IEmailSender
{
    void InviaEmail(string smtpHost, int porta, string destinatario, string corpo);
}
