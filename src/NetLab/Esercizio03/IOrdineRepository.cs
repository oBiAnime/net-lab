using NetLab.Dominio;

namespace NetLab.Esercizio03;

/// <summary>
/// Contratto del servizio (alto livello): caricare e salvare un ordine.
/// L'astrazione appartiene a chi la usa, non al database.
/// </summary>
public interface IOrdineRepository
{
    Ordine? GetById(int id);
    void Salva(Ordine ordine);
}
