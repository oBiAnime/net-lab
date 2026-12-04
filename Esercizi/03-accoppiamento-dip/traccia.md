# Esercizio 03 – Accoppiamento e DIP

**Quando:** dopo la sessione del 3 dicembre · **Tempo:** 10–15 minuti
**Teoria collegata:** dispensa 06 (accoppiamento, DIP, DI vs IoC, astrazione che perde, parametro vs `TimeProvider`).

## Obiettivo

Verificare *con il codice* quello che abbiamo visto a parole:

- un servizio che fa `new SqlOrdineRepository()` e `new SmtpEmailSender("smtp.azienda.it")` è **accoppiato**: il test diventa di integrazione, cambiare canale o host SMTP tocca la classe di business;
- il **DIP** (*Dependency Inversion Principle*) chiede di dipendere da astrazioni **possedute dal client** (`IOrdineRepository`, `INotificatore`), iniettate nel costruttore (**DI**, *Dependency Injection*);
- `IEmailSender.InviaEmail(smtpHost, ...)` è un'**astrazione che perde**;
- se il chiamante **conosce già** la data, va in un **parametro**; se il significato è "adesso", si inietta **`TimeProvider`**.

Il dominio cresce con `Ordine` (`src/NetLab/Dominio/Ordine.cs`). I tipi dell'esercizio 01 e 02 non vanno toccati.

## Dove si lavora

| File | Cosa fare |
|---|---|
| `src/NetLab/Esercizio03/Snippets03.cs` | **Solo leggere**, non modificare (e non chiamare `SqlOrdineRepository` / `SmtpEmailSender` nei test) |
| `src/NetLab/Esercizio03/Previsioni03.cs` | Parte A: scrivi le tue risposte |
| `src/NetLab/Esercizio03/ServizioOrdini.cs` | Parti B e C: le due `Conferma` |
| `src/NetLab/Esercizio03/IOrdineRepository.cs` e `INotificatore.cs` | **Solo leggere**: sono già il contratto giusto |

I fake per i test (`RepositoryInMemoria`, `NotificatoreSpia`) sono già in `tests/NetLab.Tests/Esercizio03/Fakes03.cs`. Il costruttore di `ServizioOrdini` è già scritto.

I test sono in `tests/NetLab.Tests/Esercizio03/`. All'inizio sono **quasi tutti rossi apposta** (10 su 12): diventano verdi man mano che completi le parti. I 2 già verdi sono dimostrazioni da leggere.

```bash
dotnet test --filter "FullyQualifiedName~Esercizio03"
```

## Parte A – Previsioni (4 minuti)

Leggi `Snippets03.cs` (il servizio accoppiato, `IEmailSender`, le sei domande). **Senza eseguire** `OrdineServiceAccoppiato.Conferma`, scrivi in `Previsioni03.cs` la risposta richiesta, e accanto, in un commento, il *perché* in una riga.

| Campo | Risposta attesa (minuscole ok) |
|---|---|
| `A1_TipoDiTest` | `integrazione` |
| `A2_ClasseDaModificare` | `OrdineServiceAccoppiato` |
| `A3_IEmailSenderRispettaDip` | `no` |
| `A4_ChiPossiedeAstrazione` | `client` (va bene anche "servizio" / "alto livello") |
| `A5_ParametroOTimeProvider` | `parametro` |
| `A6_CostruttoreConcretoEDip` | `no` |

Se una risposta non è accettata, il test **non ti dà la soluzione**: ti dà un suggerimento.

*Criterio di verifica:* tutti i test `A_PrevisioniTests` verdi, e per ognuno sai spiegare il perché.

## Parte B – `Conferma` con la data del chiamante (5 minuti)

Implementa `ServizioOrdini.Conferma(int id, DateTimeOffset dataConferma)`: è la tua soluzione della sessione, ed è quella giusta quando la data è un **input già noto**.

1. Carica l'ordine con `_repo.GetById`. Se manca, lancia `InvalidOperationException` e **non** notificare, **non** salvare.
2. Imposta `Confermato = true` e `ConfermatoIl = dataConferma`.
3. Salva con `_repo.Salva`.
4. Notifica `ordine.EmailCliente` con il messaggio esatto `$"Ordine {id} confermato"`.

Non usare `DateTime.Now` / `UtcNow` e non consultare `_orologio` in questo overload: la data è già nel parametro. Un test te lo verifica passandoti un orologio fissato al 1999.

Leggi anche i due test già verdi: il costruttore riceve astrazioni + `TimeProvider` (DIP e DI insieme; non è "DI senza DIP"); `INotificatore` non ha parametri SMTP (contrasto con `IEmailSender`).

*Criterio di verifica:* tutti i test `B_ServizioOrdiniTests` verdi.

## Parte C – `Conferma` "adesso" con `TimeProvider` (3 minuti)

Implementa `ServizioOrdini.Conferma(int id)`: il significato è "adesso", quindi l'orologio è un **servizio**. Delega all'overload della parte B passando `_orologio.GetUtcNow()` (non `DateTime.UtcNow`).

Il test usa `FakeTimeProvider` fissato al 3 dicembre 2026, 10:00 UTC. Se usi l'orologio del sistema, fallisce.

*Criterio di verifica:* il test `C_TimeProviderTests` verde.

## Domande da colloquio collegate

1. Che differenza c'è tra DIP, DI e IoC? Un costruttore `Servizio(SqlOrdineRepository repo)` quale dei tre rispetta? (A6)
2. Perché si chiama *inversione*? Chi possiede `INotificatore`? (A4)
3. Perché `IEmailSender.InviaEmail(smtpHost, ...)` è un'astrazione che perde? (A3)
4. Quando usi un parametro `dataConferma` e quando `TimeProvider`? (A5, parti B e C)

## Quando hai finito

```bash
git add Esercizi/03-accoppiamento-dip src/NetLab/Dominio/Ordine.cs src/NetLab/Esercizio03 tests/NetLab.Tests/Esercizio03 README.md tests/NetLab.Tests/NetLab.Tests.csproj tests/NetLab.Tests/Infrastruttura/Verifica.cs
git commit -m "Esercizio 03"
git push
```

(I passi completi, inclusa la cartella `C:\sviluppo\source\repos\net-lab`, sono in `AGGIORNA-03.md` che accompagna lo zip.)

Nell'esercizio 04 entreremo nel contenitore (`IServiceCollection`) e nei lifetime: Transient, Scoped, Singleton e la captive dependency.
