# Aggiornare NetLab con l'esercizio 04

Questo foglio aggiunge l'esercizio 04 (DI, lifetime e captive dependency) sopra il laboratorio che hai già in

`C:\sviluppo\source\repos\net-lab`

(la cartella si chiama `net-lab`, con il trattino; la solution e i progetti si chiamano `NetLab`.)

Lo zip contiene **solo i file nuovi o aggiornati** del 04. Non sovrascrive le tue soluzioni degli esercizi 01, 02 e 03 (`Previsioni01.cs`, `Statistiche.cs`, `CopieListe.cs`, `Cache.cs`, `Prodotto.cs`, `Prezzo.cs`, `ServizioOrdini.cs`, `Previsioni03.cs`, ecc.).

**Prerequisito:** devi aver già applicato l'aggiornamento dell'esercizio 03 (file `NetLab-esercizio-03.zip`). L'esercizio 04 riusa `INotificatore`, `IOrdineRepository`, `ServizioOrdini`, `Ordine` e i fake di `tests\NetLab.Tests\Esercizio03\Fakes03.cs`. **Non** serve aver finito l'esercizio 03.

Apri **Windows PowerShell** e incolla i comandi un blocco alla volta. Regola il percorso dello zip se l'hai salvato altrove.

---

## 1. Chiudi Visual Studio (o Rider / VS Code)

Così i file del progetto non sono in uso mentre li copi.

## 2. Estrai lo zip sopra la cartella del repository

```powershell
$zip  = "$env:USERPROFILE\Downloads\NetLab-esercizio-04.zip"
$repo = "C:\sviluppo\source\repos\net-lab"
Expand-Archive -Path $zip -DestinationPath $repo -Force
```

Dopo l'estrazione devi vedere, tra gli altri:

- `Esercizi\04-di-lifetimes-captive\traccia.md`
- `src\NetLab\Esercizio04\` (8 file `.cs`)
- `tests\NetLab.Tests\Esercizio04\` (4 file `.cs`)

`AGGIORNA-04.md` (questo foglio) può restare nella cartella come promemoria: **non** è obbligatorio metterlo nel commit.

## 3. File condivisi toccati da questo aggiornamento

Sono modifiche **additive**, ma conviene saperlo se avevi cambiato gli stessi file a mano:

| File | Che cosa cambia |
|---|---|
| `README.md` | L'esercizio 04 risulta **Pronto** (sabato 5 dicembre); l'albero delle cartelle include `Esercizio04`. |
| `src\NetLab\NetLab.csproj` | Aggiunto il pacchetto NuGet `Microsoft.Extensions.DependencyInjection` (9.0.11): è il contenitore DI (*Dependency Injection*) di .NET. |
| `tests\NetLab.Tests\Infrastruttura\Verifica.cs` | Aggiunte solo le costanti `Traccia04` e `Previsioni04` (i test 01, 02 e 03 restano com'erano). |
| `Esercizi\04-di-lifetimes-captive\README.md` | Il segnaposto è sostituito da un puntatore alla traccia. |

Il progetto dei test (`NetLab.Tests.csproj`) **non cambia**: eredita il pacchetto dal progetto `NetLab`.

## 4. Ripristina i pacchetti e verifica

```powershell
cd C:\sviluppo\source\repos\net-lab
dotnet restore
dotnet test --filter "FullyQualifiedName~Esercizio04"
```

`dotnet restore` scarica il nuovo pacchetto da NuGet (serve la rete: se sul PC aziendale NuGet è bloccato e vedi un errore di restore, copiami il messaggio e lo risolviamo insieme).

All'inizio è **normale** vedere i test del 04 quasi tutti rossi: **20 falliti, 5 già verdi, su 25 totali**. I 5 verdi sono dimostrazioni da leggere. Diventano verdi quando completi la traccia. I dettagli sono in `Esercizi\04-di-lifetimes-captive\traccia.md`:

| Parte | Tempo | Cosa |
|---|---|---|
| A | 5 min | previsioni sui lifetime (Transient, Scoped, Singleton) e sulla captive dependency |
| B | 10 min | il composition root: registrare i servizi con `ServiceCollection` |
| C | 12–15 min | correggere la captive dependency (Singleton che cattura uno Scoped) |
| D | 8 min, facoltativa | registrazioni multiple con `IEnumerable<T>` e `TryAdd` |

I test degli esercizi 01, 02 e 03 non vengono toccati da questo zip: restano nello stato in cui li avevi lasciati.

Riapri la solution `NetLab.sln`.

## 5. Quando hai finito l'esercizio: add, commit, push

Controlla con `git status` che non siano finiti nel commit file dell'01, del 02 o del 03 che non intendevi modificare.

```powershell
cd C:\sviluppo\source\repos\net-lab

git add README.md `
  Esercizi/04-di-lifetimes-captive `
  src/NetLab/NetLab.csproj `
  src/NetLab/Esercizio04 `
  tests/NetLab.Tests/Esercizio04 `
  tests/NetLab.Tests/Infrastruttura/Verifica.cs

git status
git commit -m "Esercizio 04"
git push
```

Se hai fatto solo le parti A–C, committa comunque: i test della parte D resteranno rossi e va bene. Poi dimmi che hai fatto il push e li guardiamo insieme.
