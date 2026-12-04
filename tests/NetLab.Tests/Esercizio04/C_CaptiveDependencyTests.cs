using Microsoft.Extensions.DependencyInjection;
using NetLab.Dominio;
using NetLab.Esercizio03;
using NetLab.Esercizio04;
using NetLab.Tests.Esercizio03;
using NetLab.Tests.Infrastruttura;

namespace NetLab.Tests.Esercizio04;

/// <summary>Parte C: scoprire e correggere la captive dependency (Singleton che cattura uno Scoped).</summary>
public class C_CaptiveDependencyTests
{
    private const string Traccia = Verifica.Traccia04;

    /// <summary>Registra un repository finto con un ordine (id 1) e poi la cache da correggere.</summary>
    private static ServiceCollection Registrazioni()
    {
        var repo = new RepositoryInMemoria();
        repo.Aggiungi(new Ordine { Id = 1, EmailCliente = "anna@esempio.it" });
        var services = new ServiceCollection();
        services.AddSingleton<IOrdineRepository>(repo);
        services.RegistraCache();
        return services;
    }

    [Fact]
    public void Dimostrazione_il_provider_validato_scopre_la_captive_dependency()
    {
        // Test già verde: guarda il messaggio dell'eccezione. È quello che vedresti in produzione se qualcuno
        // attivasse ValidateScopes (di default nel Generic Host è attivo solo in Development).
        var services = new ServiceCollection();
        services.AddScoped<Sonda>();
        services.AddSingleton<ConsumatoreSingleton>();

        var eccezione = Assert.Throws<AggregateException>(() => CompositionRoot.CostruisciProvider(services));
        Assert.Contains("scoped", eccezione.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Il_provider_validato_accetta_le_registrazioni_della_cache()
    {
        // Rosso finché CacheOrdini (Singleton) cattura il ContestoDati (Scoped).
        var eccezione = Record.Exception(() => CompositionRoot.CostruisciProvider(Registrazioni()).Dispose());

        Assert.True(eccezione is null,
            "La validazione trova ancora un problema di lifetime. Rileggi la traccia, parte C. " +
            "Messaggio del contenitore: " + eccezione?.GetBaseException().Message);
    }

    [Fact]
    public void Ogni_operazione_usa_un_contesto_nuovo_e_lo_chiude()
    {
        // Provider SENZA validazione: il test misura il comportamento, non guarda gli errori del contenitore.
        using var sp = CompositionRoot.CostruisciProvider(Registrazioni(), validazione: false);
        var registro = sp.GetRequiredService<RegistroContesti>();

        for (var i = 0; i < 3; i++)
        {
            using var scope = sp.CreateScope();
            var cache = scope.ServiceProvider.GetRequiredService<CacheOrdini>();
            Assert.NotNull(cache.Trova(1));
        }

        Assert.True(registro.Creati == 3,
            $"Dopo 3 operazioni ti aspetti 3 ContestoDati distinti, invece ne sono stati creati {registro.Creati}: " +
            "la cache sta riusando lo stesso contesto (captive dependency).");
        Assert.True(registro.Distrutti == 3,
            $"Ogni contesto va chiuso alla fine della sua operazione: distrutti {registro.Distrutti} su 3.");
    }

    [Fact]
    public void La_cache_continua_a_funzionare_dopo_la_chiusura_del_primo_scope()
    {
        using var sp = CompositionRoot.CostruisciProvider(Registrazioni(), validazione: false);

        using (var s1 = sp.CreateScope())
            Assert.NotNull(s1.ServiceProvider.GetRequiredService<CacheOrdini>().Trova(1));

        using var s2 = sp.CreateScope();
        var cache = s2.ServiceProvider.GetRequiredService<CacheOrdini>();
        Assert.NotNull(cache.Trova(1));
        Assert.Null(cache.Trova(999));
    }
}
