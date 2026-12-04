using Microsoft.Extensions.DependencyInjection;
using NetLab.Dominio;
using NetLab.Esercizio03;
using NetLab.Esercizio04;
using NetLab.Tests.Esercizio03;
using NetLab.Tests.Infrastruttura;

namespace NetLab.Tests.Esercizio04;

/// <summary>Parte B: registrare i servizi nel composition root e verificarne i lifetime.</summary>
public class B_CompositionRootTests
{
    private const string Traccia = Verifica.Traccia04;

    private static ServiceProvider Costruisci()
    {
        var services = new ServiceCollection();
        Verifica.Implementato(() => services.RegistraServizi(), "CompositionRoot.RegistraServizi", Traccia);
        return CompositionRoot.CostruisciProvider(services);
    }

    [Fact]
    public void Pure_DI_senza_contenitore_funziona()
    {
        // Test già verde: il contenitore NON è obbligatorio. Nei test unitari costruisci il servizio "a mano"
        // passando i fake (pure DI): il costruttore di ServizioOrdini chiede solo astrazioni.
        var servizio = new ServizioOrdini(new RepositoryInMemoria(), new NotificatoreSpia(), TimeProvider.System);
        Assert.NotNull(servizio);
    }

    [Fact]
    public void GetService_restituisce_null_GetRequiredService_lancia()
    {
        // Test già verde: la differenza tra le due chiamate per un servizio NON registrato.
        using var sp = new ServiceCollection().BuildServiceProvider();
        Assert.Null(sp.GetService<INotificatore>());
        Assert.Throws<InvalidOperationException>(() => sp.GetRequiredService<INotificatore>());
    }

    [Fact]
    public void ServizioOrdini_si_risolve_e_le_registrazioni_passano_ValidateOnBuild()
    {
        // Se manca una registrazione (IOrdineRepository, INotificatore, TimeProvider) la costruzione del provider
        // con ValidateOnBuild lancia subito, senza aspettare che qualcuno chieda il servizio.
        var eccezione = Record.Exception(() =>
        {
            using var sp = Costruisci();
            using var scope = sp.CreateScope();
            Assert.NotNull(scope.ServiceProvider.GetRequiredService<ServizioOrdini>());
        });

        if (eccezione is Xunit.Sdk.XunitException) throw eccezione;
        Assert.True(eccezione is null,
            "Il provider non riesce a costruire ServizioOrdini. Messaggio del contenitore: " + eccezione?.Message);
    }

    [Fact]
    public void TimeProvider_e_Singleton_ed_e_quello_di_sistema()
    {
        using var sp = Costruisci();
        using var s1 = sp.CreateScope();
        using var s2 = sp.CreateScope();
        var a = s1.ServiceProvider.GetRequiredService<TimeProvider>();
        var b = s2.ServiceProvider.GetRequiredService<TimeProvider>();
        Assert.Same(a, b);
        Assert.Same(TimeProvider.System, a);
    }

    [Fact]
    public void Repository_e_Singleton_e_l_implementazione_in_memoria()
    {
        using var sp = Costruisci();
        using var s1 = sp.CreateScope();
        using var s2 = sp.CreateScope();
        var a = s1.ServiceProvider.GetRequiredService<IOrdineRepository>();
        var b = s2.ServiceProvider.GetRequiredService<IOrdineRepository>();
        Assert.IsType<OrdineRepositoryInMemoria>(a);
        Assert.True(ReferenceEquals(a, b),
            "IOrdineRepository deve essere Singleton: è lo store condiviso, tutti gli scope devono vedere gli stessi ordini.");
    }

    [Fact]
    public void Notificatore_e_Transient_e_l_email()
    {
        using var sp = Costruisci();
        using var scope = sp.CreateScope();
        var a = scope.ServiceProvider.GetRequiredService<INotificatore>();
        var b = scope.ServiceProvider.GetRequiredService<INotificatore>();
        Assert.IsType<NotificatoreEmail>(a);
        Assert.False(ReferenceEquals(a, b),
            "INotificatore deve essere Transient: è leggero e senza stato, ogni risoluzione ne crea uno nuovo.");
    }

    [Fact]
    public void ServizioOrdini_e_Scoped()
    {
        using var sp = Costruisci();
        using var s1 = sp.CreateScope();
        using var s2 = sp.CreateScope();

        var a1 = s1.ServiceProvider.GetRequiredService<ServizioOrdini>();
        var a2 = s1.ServiceProvider.GetRequiredService<ServizioOrdini>();
        var b = s2.ServiceProvider.GetRequiredService<ServizioOrdini>();

        Assert.True(ReferenceEquals(a1, a2), "Nello stesso scope ServizioOrdini deve essere la stessa istanza (Scoped, non Transient).");
        Assert.False(ReferenceEquals(a1, b), "In scope diversi ServizioOrdini deve essere un'istanza diversa (Scoped, non Singleton).");
    }

    [Fact]
    public void Gli_ordini_aggiunti_al_repository_si_vedono_da_ogni_scope()
    {
        using var sp = Costruisci();
        using (var s1 = sp.CreateScope())
        {
            var repo = (OrdineRepositoryInMemoria)s1.ServiceProvider.GetRequiredService<IOrdineRepository>();
            repo.Aggiungi(new Ordine { Id = 42, EmailCliente = "anna@esempio.it" });
        }

        using var s2 = sp.CreateScope();
        var visto = s2.ServiceProvider.GetRequiredService<IOrdineRepository>().GetById(42);
        Assert.NotNull(visto);
    }
}
