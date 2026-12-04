using Microsoft.Extensions.DependencyInjection;
using NetLab.Esercizio04;
using NetLab.Tests.Infrastruttura;
using P = NetLab.Esercizio04.Previsioni04;

namespace NetLab.Tests.Esercizio04;

/// <summary>
/// Parte A: la tua risposta viene confrontata con il comportamento REALE del contenitore
/// (il test lo esegue davvero, tu no: la previsione la fai prima, a mente).
/// </summary>
public class A_PrevisioniTests
{
    private const string Traccia = Verifica.Traccia04;

    [Fact]
    public void A1_TransientStessoScope() => Confronta(P.A1_TransientStessoScope, "A1",
        SiNo(StessaIstanzaNelloScope(s => s.AddTransient<Sonda>())),
        "Transient = una istanza nuova a OGNI risoluzione, anche se lo scope è lo stesso.");

    [Fact]
    public void A2_ScopedStessoScope() => Confronta(P.A2_ScopedStessoScope, "A2",
        SiNo(StessaIstanzaNelloScope(s => s.AddScoped<Sonda>())),
        "Scoped = una istanza per scope: dentro lo stesso scope chi la chiede riceve sempre la stessa.");

    [Fact]
    public void A3_ScopedScopeDiversi() => Confronta(P.A3_ScopedScopeDiversi, "A3",
        SiNo(StessaIstanzaInScopeDiversi(s => s.AddScoped<Sonda>())),
        "Ogni scope ha le sue istanze Scoped: scope diversi, istanze diverse.");

    [Fact]
    public void A4_SingletonScopeDiversi() => Confronta(P.A4_SingletonScopeDiversi, "A4",
        SiNo(StessaIstanzaInScopeDiversi(s => s.AddSingleton<Sonda>())),
        "Singleton = una istanza per provider radice: gli scope delegano alla radice.");

    [Fact]
    public void A5_CaptiveSenzaValidazione() => Confronta(P.A5_CaptiveSenzaValidazione, "A5",
        CaptiveLanciaEccezione(validazione: false) ? "eccezione" : "nessuna",
        "Senza opzioni il provider NON controlla le durate: il Singleton viene creato e basta (ed è proprio questo il problema).",
        "eccezione", "nessuna");

    [Fact]
    public void A6_CaptiveConValidazione() => Confronta(P.A6_CaptiveConValidazione, "A6",
        CaptiveLanciaEccezione(validazione: true) ? "eccezione" : "nessuna",
        "ValidateScopes e ValidateOnBuild servono proprio a scoprire questo errore.",
        "eccezione", "nessuna");

    // ---- i veri esperimenti ---------------------------------------------------------------------

    private static bool StessaIstanzaNelloScope(Action<IServiceCollection> registra)
    {
        var services = new ServiceCollection();
        registra(services);
        using var sp = services.BuildServiceProvider();
        using var scope = sp.CreateScope();
        var a = scope.ServiceProvider.GetRequiredService<Sonda>();
        var b = scope.ServiceProvider.GetRequiredService<Sonda>();
        return a.Id == b.Id;
    }

    private static bool StessaIstanzaInScopeDiversi(Action<IServiceCollection> registra)
    {
        var services = new ServiceCollection();
        registra(services);
        using var sp = services.BuildServiceProvider();
        Guid primo, secondo;
        using (var s1 = sp.CreateScope()) primo = s1.ServiceProvider.GetRequiredService<Sonda>().Id;
        using (var s2 = sp.CreateScope()) secondo = s2.ServiceProvider.GetRequiredService<Sonda>().Id;
        return primo == secondo;
    }

    private static bool CaptiveLanciaEccezione(bool validazione)
    {
        var services = new ServiceCollection();
        services.AddScoped<Sonda>();
        services.AddSingleton<ConsumatoreSingleton>();
        try
        {
            using var sp = validazione
                ? services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true })
                : services.BuildServiceProvider();
            sp.GetRequiredService<ConsumatoreSingleton>();
            return false;
        }
        catch (Exception ex) when (ex is InvalidOperationException or AggregateException)
        {
            return true;
        }
    }

    private static string SiNo(bool valore) => valore ? "si" : "no";

    // ---- confronto -------------------------------------------------------------------------------

    private static void Confronta(string? previsto, string nome, string reale, string suggerimento, params string[] _)
    {
        if (previsto is null)
        {
            Verifica.Previsione<string?>(null, reale, nome, suggerimento, Verifica.Previsioni04);
            return;
        }

        var n = Normalizza(previsto);
        if (n != reale)
            Verifica.Previsione(previsto, reale, nome, suggerimento, Verifica.Previsioni04);
    }

    /// <summary>Riduce le risposte libere (sì, SI, yes, nessuna eccezione, …) a "si" / "no" / "eccezione" / "nessuna".</summary>
    internal static string Normalizza(string risposta)
    {
        var n = risposta.Trim().ToLowerInvariant().Replace('ì', 'i');
        if (n.StartsWith("nessun") || n.Contains("non lancia") || n.Contains("nessuna")) return "nessuna";
        if (n.Contains("eccezione") || n.Contains("errore") || n.Contains("exception") || n.Contains("lancia")) return "eccezione";
        if (n is "si" or "yes" or "true" or "vero" || n.StartsWith("si ") || n.StartsWith("si,")) return "si";
        if (n is "no" or "false" or "falso" || n.StartsWith("no ") || n.StartsWith("no,")) return "no";
        return n;
    }
}
