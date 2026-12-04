using NetLab.Dominio;

namespace NetLab.Esercizio04;

/// <summary>
/// PARTE C – Questa classe è registrata come SINGLETON (vedi CompositionRoot.RegistraCache) ma riceve un
/// <see cref="ContestoDati"/>, che è SCOPED: captive dependency.
/// È il bug classico del colloquio ("il DbContext catturato da un Singleton").
/// Correggi in UNO dei due modi (vedi traccia, parte C):
///   1. cambi il lifetime della registrazione in CompositionRoot.RegistraCache (e lasci la classe com'è);
///   2. oppure lasci Singleton e riscrivi questa classe con IServiceScopeFactory: a ogni Trova crei uno scope,
///      risolvi lì il ContestoDati, lo usi e lo chiudi.
/// </summary>
public class CacheOrdini
{
    private readonly ContestoDati _contesto;

    public CacheOrdini(ContestoDati contesto) => _contesto = contesto;

    public Ordine? Trova(int id)
    {
        // TODO Esercizio 04 – parte C: se scegli la strada 2, qui crei lo scope e risolvi il ContestoDati.
        return _contesto.Trova(id);
    }
}
