using ColloquioNetLab.Dominio;
using Xunit.Sdk;

namespace ColloquioNetLab.Tests.Esercizio01;

/// <summary>Parte E (bonus): Prezzo implementa IEquatable&lt;Prezzo&gt; per confronti senza boxing.</summary>
public class E_BonusTests
{
    [Fact]
    public void Prezzo_implementa_IEquatable()
    {
        if (!typeof(IEquatable<Prezzo>).IsAssignableFrom(typeof(Prezzo)))
            throw new XunitException("BONUS: fai implementare a Prezzo l'interfaccia IEquatable<Prezzo> (vedi traccia, parte E).");

        // Il cast passa da object perché il test deve compilare anche prima che tu aggiunga l'interfaccia.
        // (object) = boxing! Sapresti dire perché anche il cast a interfaccia, da solo, provocherebbe un boxing?
        var a = (IEquatable<Prezzo>)(object)new Prezzo(1m, "EUR");
        Assert.True(a.Equals(new Prezzo(1m, "EUR")));
        Assert.False(a.Equals(new Prezzo(1m, "USD")));
        Assert.False(a.Equals(new Prezzo(2m, "EUR")));
    }
}
