namespace NetLab.Esercizio04;

/// <summary>
/// Una "sonda": ogni istanza ha un <see cref="Id"/> (un Guid, cioè un Globally Unique Identifier)
/// generato alla creazione. Se due variabili hanno lo stesso Id, il contenitore ha dato la STESSA istanza;
/// se hanno Id diversi, ne ha create due.
/// Solo da leggere: serve alla parte A.
/// </summary>
public class Sonda
{
    public Guid Id { get; } = Guid.NewGuid();
}
