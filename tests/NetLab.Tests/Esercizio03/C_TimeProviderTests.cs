using NetLab.Dominio;
using NetLab.Esercizio03;
using NetLab.Tests.Infrastruttura;
using Microsoft.Extensions.Time.Testing;

namespace NetLab.Tests.Esercizio03;

/// <summary>Parte C: Conferma() senza data usa l'orologio iniettato, non DateTime.Now / UtcNow.</summary>
public class C_TimeProviderTests
{
    private const string Traccia = Verifica.Traccia03;
    private static readonly DateTimeOffset IstanteFisso = new(2026, 12, 3, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Conferma_senza_data_usa_TimeProvider()
    {
        var ordine = new Ordine { Id = 5, EmailCliente = "bea@esempio.it" };
        var repo = new RepositoryInMemoria();
        repo.Aggiungi(ordine);
        var spia = new NotificatoreSpia();
        var orologio = new FakeTimeProvider(IstanteFisso);
        var servizio = new ServizioOrdini(repo, spia, orologio);

        Verifica.Implementato(() => servizio.Conferma(5), "ServizioOrdini.Conferma(int)", Traccia);

        Assert.True(ordine.Confermato);
        Assert.Equal(IstanteFisso, ordine.ConfermatoIl);
        Assert.Equal("bea@esempio.it", Assert.Single(spia.Invii).Destinatario);
        Assert.Equal("Ordine 5 confermato", spia.Invii[0].Messaggio);
        Assert.Equal(1, repo.Salvataggi);
    }
}
