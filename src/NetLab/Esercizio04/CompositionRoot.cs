using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NetLab.Esercizio03;

namespace NetLab.Esercizio04;

/// <summary>
/// Il "composition root": l'unico posto che sa quale classe concreta implementa quale astrazione e con quale
/// lifetime. Tutto il resto del codice (ServizioOrdini, CacheOrdini, …) riceve le dipendenze dal costruttore e
/// non sa nemmeno che esiste un contenitore.
/// In un'app vera questo codice starebbe in Program.cs; qui lo teniamo in una classe per poterlo testare.
/// </summary>
public static class CompositionRoot
{
    /// <summary>
    /// PARTE B – Registra i servizi di <see cref="ServizioOrdini"/> con questi lifetime:
    ///   TimeProvider      → Singleton, l'istanza TimeProvider.System
    ///   IOrdineRepository → Singleton, OrdineRepositoryInMemoria (è lo store condiviso, ed è thread-safe)
    ///   INotificatore     → Transient, NotificatoreEmail (leggero, senza stato)
    ///   ServizioOrdini    → Scoped (è un'unità di lavoro: a breve dipenderà da cose Scoped)
    /// </summary>
    public static IServiceCollection RegistraServizi(this IServiceCollection services)
    {
        // TODO Esercizio 04 – parte B: AddSingleton / AddTransient / AddScoped, poi return services.
        throw new NotImplementedException("TODO Esercizio 04 – parte B: implementa CompositionRoot.RegistraServizi");
    }

    /// <summary>
    /// PARTE C – Registra la cache e il suo contesto dati. Le prime due righe sono a posto.
    /// La terza contiene il bug (o la sua metà): vedi <see cref="CacheOrdini"/> e la traccia.
    /// </summary>
    public static IServiceCollection RegistraCache(this IServiceCollection services)
    {
        services.AddSingleton<RegistroContesti>();   // strumento di misura: Singleton, non toccare
        services.AddScoped<ContestoDati>();          // unità di lavoro: Scoped, non toccare
        services.AddSingleton<CacheOrdini>();        // <-- captive dependency: Singleton che riceve uno Scoped
        return services;
    }

    /// <summary>
    /// PARTE D (facoltativa) – Registra i tre canali (NotificatoreEmail, NotificatoreSms, NotificatorePush) come
    /// <see cref="INotificatore"/> Singleton, in questo ordine, così che <c>IEnumerable&lt;INotificatore&gt;</c>
    /// li restituisca tutti e tre.
    /// </summary>
    public static IServiceCollection RegistraCanali(this IServiceCollection services)
    {
        // TODO Esercizio 04 – parte D: tre registrazioni dello stesso servizio.
        throw new NotImplementedException("TODO Esercizio 04 – parte D: implementa CompositionRoot.RegistraCanali");
    }

    /// <summary>
    /// PARTE D (facoltativa) – Come farebbe una libreria: registra <see cref="NotificatoreEmail"/> come
    /// <see cref="INotificatore"/> Singleton SOLO SE l'applicazione non ha già registrato un INotificatore.
    /// (Suggerimento: i metodi TryAdd… stanno nel namespace Microsoft.Extensions.DependencyInjection.Extensions, già importato.)
    /// </summary>
    public static IServiceCollection AggiungiNotificatoreDiDefault(this IServiceCollection services)
    {
        // TODO Esercizio 04 – parte D: registrazione "solo se manca".
        throw new NotImplementedException("TODO Esercizio 04 – parte D: implementa CompositionRoot.AggiungiNotificatoreDiDefault");
    }

    /// <summary>
    /// Costruisce il provider. Con <paramref name="validazione"/> = true attiva ValidateScopes e ValidateOnBuild
    /// (come farebbe un buon test di CI). Già scritto: solo da leggere.
    /// </summary>
    public static ServiceProvider CostruisciProvider(IServiceCollection services, bool validazione = true) =>
        services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = validazione,
            ValidateOnBuild = validazione,
        });
}
