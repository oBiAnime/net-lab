# Esercizio 04 – DI, lifetime e captive dependency

**Quando:** sabato 5 dicembre, al PC · **Tempo:** 30–60 minuti in totale, in quattro parti da 5–15 minuti (la D è facoltativa)
**Teoria collegata:** dispensa 07 (il contenitore DI di .NET, i tre lifetime, gli scope, la captive dependency, `ValidateScopes` e `ValidateOnBuild`, registrazioni multiple e `TryAdd`).
**Prerequisito:** aver applicato l'aggiornamento dell'esercizio 03 (qui riusiamo `INotificatore`, `IOrdineRepository`, `ServizioOrdini`, `Ordine` e i fake di `Fakes03.cs`). **Non** serve aver finito l'esercizio 03: i test del 04 non chiamano `Conferma`.

## Obiettivo

Nell'esercizio 03 abbiamo tolto i `new` di infrastruttura da `ServizioOrdini`: le dipendenze arrivano dal costruttore (**DI**, *Dependency Injection*, e **DIP**, *Dependency Inversion Principle*). Ma **qualcuno** deve pur fare i `new`. Qui lo fa il **contenitore** di .NET (il pacchetto `Microsoft.Extensions.DependencyInjection`), configurato in un solo posto, il **composition root**. Verifichi *con il codice*:

- che cosa significano **Transient**, **Scoped** e **Singleton**: quante istanze crea il contenitore, e quando;
- che cos'è uno **scope** e come se ne crea uno (`IServiceScopeFactory.CreateScope()`);
- che cos'è una **captive dependency** (uno Scoped "prigioniero" di un Singleton), perché è un bug e come la scoprono `ValidateScopes` e `ValidateOnBuild`;
- come si usano le **registrazioni multiple** (`IEnumerable<T>`) e `TryAdd…`.

Il pacchetto `Microsoft.Extensions.DependencyInjection` (9.0.11) è già nel progetto `src/NetLab`: al primo `dotnet test` viene scaricato da solo.

## Dove si lavora

| File | Cosa fare |
|---|---|
| `src/NetLab/Esercizio04/Snippets04.cs` | **Solo leggere**: le domande della parte A |
| `src/NetLab/Esercizio04/Previsioni04.cs` | Parte A (e domande D1–D2): scrivi le tue risposte |
| `src/NetLab/Esercizio04/CompositionRoot.cs` | Parte B (`RegistraServizi`), parte C (`RegistraCache`), parte D (`RegistraCanali`, `AggiungiNotificatoreDiDefault`) |
| `src/NetLab/Esercizio04/CacheOrdini.cs` | Parte C: la classe da correggere, se scegli la strada 2 |
| `src/NetLab/Esercizio04/Sonda.cs`, `ContestoDati.cs`, `Canali.cs`, `OrdineRepositoryInMemoria.cs` | **Solo leggere**: i mattoncini già pronti |

I test sono in `tests/NetLab.Tests/Esercizio04/` (`A_…`, `B_…`, `C_…`, `D_…`). All'inizio sono **rossi apposta, 20 su 25**: diventano verdi man mano. I 5 già verdi sono dimostrazioni o controlli da leggere (nel codice dei test c'è scritto "Test già verde").

```bash
dotnet test --filter "FullyQualifiedName~Esercizio04"
```

## Parte A – Previsioni sui lifetime (5 minuti)

Leggi `Snippets04.cs`: una classe `Sonda` ha un `Guid` (*Globally Unique Identifier*, un identificatore unico) generato alla creazione. Due variabili con lo stesso `Id` sono **la stessa istanza**. **Senza eseguire nulla**, compila `Previsioni04.cs` (A1–A6) e accanto, in un commento, scrivi il *perché* in una riga: è la frase che diresti al colloquio.

| Campo | Domanda | Risposta |
|---|---|---|
| `A1_TransientStessoScope` | Transient, due risoluzioni nello stesso scope: stessa istanza? | `si` / `no` |
| `A2_ScopedStessoScope` | Scoped, due risoluzioni nello stesso scope: stessa istanza? | `si` / `no` |
| `A3_ScopedScopeDiversi` | Scoped, una risoluzione in due scope diversi: stessa istanza? | `si` / `no` |
| `A4_SingletonScopeDiversi` | Singleton, una risoluzione in due scope diversi: stessa istanza? | `si` / `no` |
| `A5_CaptiveSenzaValidazione` | Singleton che riceve uno Scoped, provider senza opzioni: eccezione? | `eccezione` / `nessuna` |
| `A6_CaptiveConValidazione` | Stessa registrazione con `ValidateScopes` + `ValidateOnBuild`: eccezione? | `eccezione` / `nessuna` |

Il test **esegue davvero** l'esperimento e confronta il risultato con la tua previsione: se sbagli, ti dà un suggerimento, non la soluzione. Il valore di questa parte sta nel prevedere *prima*.

*Criterio di verifica:* i 6 test di `A_PrevisioniTests` verdi, e per ognuno sai spiegare il perché.

## Parte B – Il composition root (10 minuti)

Apri `CompositionRoot.cs` e implementa `RegistraServizi(this IServiceCollection services)`. Registra, con questi lifetime:

| Servizio | Implementazione | Lifetime | Perché |
|---|---|---|---|
| `TimeProvider` | `TimeProvider.System` (l'istanza) | Singleton | un solo orologio di sistema per tutti |
| `IOrdineRepository` | `OrdineRepositoryInMemoria` | Singleton | è lo store condiviso, ed è già thread-safe |
| `INotificatore` | `NotificatoreEmail` | Transient | leggero e senza stato |
| `ServizioOrdini` | se stesso | Scoped | è un'unità di lavoro: nella parte C dipenderà da cose Scoped |

Il metodo deve restituire `services` (così si può concatenare). **Non** serve toccare `ServizioOrdini`: il suo costruttore è già giusto, è il contenitore che lo chiama.

I test costruiscono il provider con `CompositionRoot.CostruisciProvider(services)`, che attiva `ValidateOnBuild`: se dimentichi una registrazione, il provider lo dice subito. Poi controllano i lifetime con `CreateScope()` (stessa istanza nello stesso scope? e in scope diversi?).

Leggi anche i 2 test già verdi: la **pure DI** (costruire il servizio "a mano", senza contenitore, passando i fake) funziona e nei test unitari è la scelta normale; `GetService` restituisce `null` per un servizio non registrato, `GetRequiredService` lancia.

*Criterio di verifica:* tutti i test `B_CompositionRootTests` verdi.

## Parte C – La captive dependency (12–15 minuti)

`CacheOrdini` è registrata come **Singleton** (guarda `RegistraCache`) ma nel costruttore riceve un `ContestoDati`, che è **Scoped**. `ContestoDati` fa il ruolo del `DbContext` di **EF Core** (*Entity Framework Core*, l'**ORM**, *Object-Relational Mapper*, di Microsoft): è l'unità di lavoro di una singola operazione, non va condiviso e va chiuso (`Dispose`) alla fine. È il bug classico del colloquio.

1. Leggi il test già verde `Dimostrazione_il_provider_validato_scopre_la_captive_dependency`: guarda il messaggio dell'eccezione.
2. Lancia i test della parte C: il test `Il_provider_validato_accetta_le_registrazioni_della_cache` è rosso con lo stesso messaggio, su `CacheOrdini`. Il test `Ogni_operazione_usa_un_contesto_nuovo_e_lo_chiude` è rosso perché il contesto creato è **uno solo** per tutte le operazioni.
3. **Correggi** scegliendo UNA di queste strade (sono le prime due della sezione 4.2 della dispensa):
   - **Strada 1 – cambia lifetime.** In `RegistraCache` registra `CacheOrdini` come Scoped. La classe resta com'è.
   - **Strada 2 – crea uno scope quando serve.** `CacheOrdini` resta Singleton, ma nel costruttore chiede `IServiceScopeFactory` (che è Singleton, quindi sicuro da tenere). In `Trova` crei uno scope con `CreateScope()` (e `using`), risolvi lì `ContestoDati` con `GetRequiredService`, lo usi e lasci chiudere lo scope.
4. Se hai tempo, prova **anche l'altra**: i test accettano entrambe. Poi scrivi in un commento in cima a `CacheOrdini.cs` quale useresti in un progetto vero e perché.

Perché i test funzionano con entrambe le strade: ogni "operazione" è `using var scope = sp.CreateScope()` + `GetRequiredService<CacheOrdini>()` + `Trova(1)`. Dopo 3 operazioni devono esserci stati **3 contesti creati e 3 chiusi** (li conta `RegistroContesti`). Con la captive dependency ne esiste uno solo e nessuno lo chiude. Il test `La_cache_continua_a_funzionare_dopo_la_chiusura_del_primo_scope` è un controllo di non regressione: è già verde e deve restare verde.

*Criterio di verifica:* tutti i test `C_CaptiveDependencyTests` verdi, e riesci a spiegare a voce perché il Singleton che cattura lo Scoped è un bug anche quando "sembra funzionare".

## Parte D (facoltativa) – Registrazioni multiple e `TryAdd` (8 minuti)

Prima di scrivere codice, prevedi **D1** e **D2** in `Previsioni04.cs`, **senza eseguire**. La registrazione è questa:

```csharp
services.AddSingleton<INotificatore, NotificatoreEmail>();
services.TryAddSingleton<INotificatore, NotificatoreSms>();
services.AddSingleton<INotificatore, NotificatorePush>();
```

| Campo | Domanda | Risposta |
|---|---|---|
| `D1_TipoRicevutoDaINotificatore` | Chiedendo `INotificatore` (uno solo), che tipo ricevi? | `email` / `sms` / `push` |
| `D2_ElementiInIEnumerable` | Quanti elementi ha `IEnumerable<INotificatore>`? | un numero |

Poi implementa in `CompositionRoot.cs` (SMS sta per *Short Message Service*, il messaggio di testo del telefono):

1. `RegistraCanali`: registra `NotificatoreEmail`, `NotificatoreSms` e `NotificatorePush` come `INotificatore` Singleton, in questo ordine. `IEnumerable<INotificatore>` deve contenerli tutti e tre.
2. `AggiungiNotificatoreDiDefault`: come farebbe una libreria, registra `NotificatoreEmail` come `INotificatore` Singleton **solo se** l'applicazione non ne ha già registrato uno. I test provano entrambi i casi: contenitore vuoto e contenitore dove l'applicazione ha già scelto `NotificatoreSms`.

Il test già verde mostra `AvvisoMultiplo`, che chiede `IEnumerable<INotificatore>` e notifica su tutti i canali: aggiungere un canale è aggiungere una registrazione, la classe non cambia (Open/Closed).

*Criterio di verifica:* tutti i test `D_RegistrazioniMultipleTests` verdi.

## Domande da colloquio collegate

1. Che differenza c'è tra Transient, Scoped e Singleton? Che cos'è uno scope e chi lo crea in ASP.NET Core? E in una console o in un worker? (A1–A4, parte B)
2. Che cos'è una captive dependency? Perché con un `DbContext` è pericolosa? Come la correggi? (parte C)
3. Cosa fanno `ValidateScopes` e `ValidateOnBuild`? Sono attivi in produzione? (A5, A6, parte C)
4. Cosa ricevi se registri due implementazioni dello stesso servizio e chiedi `T`? E se chiedi `IEnumerable<T>`? A cosa serve `TryAdd`? (parte D)
5. Perché `IServiceScopeFactory` si può iniettare in un Singleton e uno Scoped no?

## Quando hai finito

```bash
git add Esercizi/04-di-lifetimes-captive src/NetLab/Esercizio04 src/NetLab/NetLab.csproj tests/NetLab.Tests/Esercizio04 README.md tests/NetLab.Tests/Infrastruttura/Verifica.cs
git commit -m "Esercizio 04"
git push
```

(I passi completi, inclusa la cartella `C:\sviluppo\source\repos\net-lab`, sono in `AGGIORNA-04.md` che accompagna lo zip.)

Nell'esercizio 05 confronteremo la classe `static`, il Singleton "fatto a mano" (`Lazy<T>`) e il Singleton del contenitore DI.
