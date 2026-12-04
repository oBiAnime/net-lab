namespace NetLab.Esercizio03;

/// <summary>
/// Contratto del servizio: avvisare qualcuno. Nessun dettaglio di email, SMS o SMTP.
/// EmailNotificatore, SmsNotificatore (o anche un PiccioneNotificatore) possono implementarla
/// senza che <see cref="ServizioOrdini"/> cambi.
/// </summary>
public interface INotificatore
{
    void Notifica(string destinatario, string messaggio);
}
