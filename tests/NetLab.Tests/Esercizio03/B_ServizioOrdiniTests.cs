using NetLab.Dominio;
using NetLab.Esercizio03;
using NetLab.Tests.Infrastruttura;
using Microsoft.Extensions.Time.Testing;

namespace NetLab.Tests.Esercizio03;

/// <summary>Parte B: Conferma con una data nota al chiamante (parametro).</summary>
public class B_ServizioOrdiniTests
{
    private const string Traccia = Verifica.Traccia03;
    private static readonly DateTimeOffset DataNota = new(2026, 12, 3, 9, 30, 0, TimeSpan.Zero);

    private static (ServizioOrdini servizio, RepositoryInMemoria repo, NotificatoreSpia spia, Ordine ordine) Crea()
    {
        var ordine = new Ordine { Id = 7, EmailCliente = "anna@esempio.it" };
        var repo = new RepositoryInMemoria();
        repo.Aggiungi(ordine);
        var spia = new NotificatoreSpia();
        // L'orologio è volutamente diverso dalla data passata come parametro: la parte B non deve consultarlo.
        var orologio = new FakeTimeProvider(new DateTimeOffset(1999, 1, 1, 0, 0, 0, TimeSpan.Zero));
        var servizio = new ServizioOrdini(repo, spia, orologio);
        return (servizio, repo, spia, ordine);
    }

    [Fact]
    public void Costruttore_dipende_da_astrazioni()
    {
        // Test già verde: il costruttore è già scritto. Aprilo e confrontalo con la teoria (DIP + DI).
        var parametri = typeof(ServizioOrdini).GetConstructors().Single().GetParameters();
        Assert.Equal(new[] { typeof(IOrdineRepository), typeof(INotificatore), typeof(TimeProvider) },
            parametri.Select(p => p.ParameterType).ToArray());
        Assert.False(parametri.Any(p => p.ParameterType.Name.StartsWith("Sql") || p.ParameterType.Name.Contains("Smtp")),
            "Il costruttore non deve chiedere classi concrete di infrastruttura (sarebbe DI senza DIP).");
    }

    [Fact]
    public void Interfaccia_INotificatore_non_espone_dettagli_smtp()
    {
        // Test già verde: è il contrasto con IEmailSender negli snippet della parte A.
        var metodi = typeof(INotificatore).GetMethods();
        Assert.Contains(metodi, m => m.Name == "Notifica");
        foreach (var p in metodi.SelectMany(m => m.GetParameters()))
        {
            var nome = p.Name + p.ParameterType.Name;
            Assert.DoesNotContain("smtp", nome, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("host", nome, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("porta", nome, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public void Conferma_con_data_imposta_flag_salva_e_notifica()
    {
        var (servizio, repo, spia, ordine) = Crea();
        Verifica.Implementato(() => servizio.Conferma(7, DataNota), "ServizioOrdini.Conferma(int, DateTimeOffset)", Traccia);

        Assert.True(ordine.Confermato);
        Assert.Equal(DataNota, ordine.ConfermatoIl);
        Assert.Equal(1, repo.Salvataggi);
        Assert.Single(spia.Invii);
        Assert.Equal("anna@esempio.it", spia.Invii[0].Destinatario);
        Assert.Equal("Ordine 7 confermato", spia.Invii[0].Messaggio);
    }

    [Fact]
    public void Conferma_con_data_non_consulta_l_orologio()
    {
        var (servizio, _, _, ordine) = Crea();
        Verifica.Implementato(() => servizio.Conferma(7, DataNota), "ServizioOrdini.Conferma(int, DateTimeOffset)", Traccia);
        Assert.Equal(DataNota, ordine.ConfermatoIl);
        Assert.NotEqual(new DateTimeOffset(1999, 1, 1, 0, 0, 0, TimeSpan.Zero), ordine.ConfermatoIl);
    }

    [Fact]
    public void Conferma_ordine_inesistente_lancia_e_non_notifica()
    {
        var (servizio, repo, spia, ordine) = Crea();
        var ex = Verifica.Esegui(() => servizio.Conferma(99, DataNota), "ServizioOrdini.Conferma(int, DateTimeOffset)", Traccia);

        Assert.IsType<InvalidOperationException>(ex);
        Assert.False(ordine.Confermato);
        Assert.Null(ordine.ConfermatoIl);
        Assert.Equal(0, repo.Salvataggi);
        Assert.Empty(spia.Invii);
    }
}
