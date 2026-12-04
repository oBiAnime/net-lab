using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NetLab.Esercizio03;
using NetLab.Esercizio04;
using NetLab.Tests.Esercizio03;
using NetLab.Tests.Infrastruttura;
using P = NetLab.Esercizio04.Previsioni04;

namespace NetLab.Tests.Esercizio04;

/// <summary>Parte D (facoltativa): IEnumerable&lt;T&gt; con registrazioni multiple e TryAdd.</summary>
public class D_RegistrazioniMultipleTests
{
    private const string Traccia = Verifica.Traccia04;

    // Le registrazioni della domanda D1/D2 (nella traccia): Add Email, TryAdd Sms, Add Push.
    private static ServiceProvider ProviderDellaDomanda()
    {
        var services = new ServiceCollection();
        services.AddSingleton<INotificatore, NotificatoreEmail>();
        services.TryAddSingleton<INotificatore, NotificatoreSms>();
        services.AddSingleton<INotificatore, NotificatorePush>();
        return services.BuildServiceProvider();
    }

    [Fact]
    public void Dimostrazione_AvvisoMultiplo_notifica_tutti_i_canali_registrati()
    {
        // Test già verde: AvvisoMultiplo chiede IEnumerable<INotificatore> e ottiene tutte le registrazioni.
        var uno = new NotificatoreSpia();
        var due = new NotificatoreSpia();
        var services = new ServiceCollection();
        services.AddSingleton<INotificatore>(uno);
        services.AddSingleton<INotificatore>(due);
        services.AddTransient<AvvisoMultiplo>();
        using var sp = services.BuildServiceProvider();

        sp.GetRequiredService<AvvisoMultiplo>().Avvisa("anna@esempio.it", "ciao");

        Assert.Single(uno.Invii);
        Assert.Single(due.Invii);
    }

    [Fact]
    public void D1_TipoRicevutoDaINotificatore()
    {
        using var sp = ProviderDellaDomanda();
        var reale = sp.GetRequiredService<INotificatore>().GetType().Name.Replace("Notificatore", "").ToLowerInvariant();
        Confronta(P.D1_TipoRicevutoDaINotificatore, "D1", reale,
            "Chiedendo il servizio singolo ricevi l'ULTIMA registrazione. Chiediti se TryAdd ha aggiunto davvero qualcosa.");
    }

    [Fact]
    public void D2_ElementiInIEnumerable()
    {
        using var sp = ProviderDellaDomanda();
        var reale = sp.GetServices<INotificatore>().Count().ToString();
        Confronta(P.D2_ElementiInIEnumerable, "D2", reale,
            "IEnumerable<T> contiene TUTTE le registrazioni che esistono davvero. TryAdd registra solo se manca.");
    }

    [Fact]
    public void RegistraCanali_registra_i_tre_canali_nell_ordine()
    {
        var services = new ServiceCollection();
        Verifica.Implementato(() => services.RegistraCanali(), "CompositionRoot.RegistraCanali", Traccia);
        using var sp = services.BuildServiceProvider();

        var tipi = sp.GetServices<INotificatore>().Select(n => n.GetType()).ToArray();

        Assert.Equal(new[] { typeof(NotificatoreEmail), typeof(NotificatoreSms), typeof(NotificatorePush) }, tipi);
        Assert.IsType<NotificatorePush>(sp.GetRequiredService<INotificatore>()); // il servizio singolo è l'ultimo registrato
    }

    [Fact]
    public void RegistraCanali_li_registra_Singleton()
    {
        var services = new ServiceCollection();
        Verifica.Implementato(() => services.RegistraCanali(), "CompositionRoot.RegistraCanali", Traccia);
        using var sp = services.BuildServiceProvider();

        var primo = sp.GetServices<INotificatore>().ToArray();
        var secondo = sp.GetServices<INotificatore>().ToArray();

        for (var i = 0; i < primo.Length; i++)
            Assert.Same(primo[i], secondo[i]);
    }

    [Fact]
    public void NotificatoreDiDefault_si_registra_se_manca()
    {
        var services = new ServiceCollection();
        Verifica.Implementato(() => services.AggiungiNotificatoreDiDefault(), "CompositionRoot.AggiungiNotificatoreDiDefault", Traccia);
        using var sp = services.BuildServiceProvider();

        Assert.IsType<NotificatoreEmail>(sp.GetRequiredService<INotificatore>());
    }

    [Fact]
    public void NotificatoreDiDefault_non_sovrascrive_la_scelta_dell_applicazione()
    {
        var services = new ServiceCollection();
        services.AddSingleton<INotificatore, NotificatoreSms>();   // l'applicazione ha già scelto
        Verifica.Implementato(() => services.AggiungiNotificatoreDiDefault(), "CompositionRoot.AggiungiNotificatoreDiDefault", Traccia);
        using var sp = services.BuildServiceProvider();

        Assert.IsType<NotificatoreSms>(sp.GetRequiredService<INotificatore>());
        Assert.Single(sp.GetServices<INotificatore>());
    }

    private static void Confronta(string? previsto, string nome, string reale, string suggerimento)
    {
        if (previsto is null)
        {
            Verifica.Previsione<string?>(null, reale, nome, suggerimento, Verifica.Previsioni04);
            return;
        }

        if (previsto.Trim().ToLowerInvariant() != reale)
            Verifica.Previsione(previsto, reale, nome, suggerimento, Verifica.Previsioni04);
    }
}
