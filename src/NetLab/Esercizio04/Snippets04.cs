namespace NetLab.Esercizio04;

/// <summary>
/// PARTE A – Codice e domande da LEGGERE (non modificare).
/// Scrivi in Previsioni04.cs le risposte, con il perché in un commento.
/// Tutte le domande riguardano la classe <see cref="Sonda"/>: ogni istanza ha un Guid diverso.
/// </summary>
public static class Snippets04
{
    // A1 – Sonda registrata con AddTransient<Sonda>(). Dentro lo STESSO scope la chiedo due volte.
    // Le due variabili puntano alla stessa istanza? Risposta: "si" oppure "no".
    public static string A1_Domanda =>
        "AddTransient<Sonda>(): nello stesso scope, due GetRequiredService<Sonda>() danno la stessa istanza?";

    // A2 – Sonda registrata con AddScoped<Sonda>(). Stesso scope, due risoluzioni.
    public static string A2_Domanda =>
        "AddScoped<Sonda>(): nello stesso scope, due GetRequiredService<Sonda>() danno la stessa istanza?";

    // A3 – Sonda Scoped. Una risoluzione in uno scope, una in un ALTRO scope.
    public static string A3_Domanda =>
        "AddScoped<Sonda>(): una risoluzione nello scope 1 e una nello scope 2 danno la stessa istanza?";

    // A4 – Sonda Singleton. Una risoluzione in uno scope, una in un ALTRO scope.
    public static string A4_Domanda =>
        "AddSingleton<Sonda>(): una risoluzione nello scope 1 e una nello scope 2 danno la stessa istanza?";

    // A5 – Il bug della captive dependency, con il provider "liscio" (nessuna opzione di validazione).
    //      services.AddScoped<Sonda>();
    //      services.AddSingleton<ConsumatoreSingleton>();
    //      var sp = services.BuildServiceProvider();                  // niente opzioni
    //      sp.GetRequiredService<ConsumatoreSingleton>();             // dal provider radice
    // Risposta: "eccezione" oppure "nessuna" (nessuna eccezione).
    public static string A5_Domanda =>
        "Singleton che riceve uno Scoped, provider SENZA validazione: risolvere il Singleton lancia un'eccezione?";

    // A6 – Stessa registrazione, ma il provider è costruito così:
    //      services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    // Risposta: "eccezione" oppure "nessuna".
    public static string A6_Domanda =>
        "Stessa registrazione, ma con ValidateScopes e ValidateOnBuild attivi: che succede?";
}

/// <summary>Un Singleton che riceve nel costruttore uno Scoped (<see cref="Sonda"/>): captive dependency.</summary>
public sealed class ConsumatoreSingleton
{
    public ConsumatoreSingleton(Sonda sonda) => Sonda = sonda;
    public Sonda Sonda { get; }
}
