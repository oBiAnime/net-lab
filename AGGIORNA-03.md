# Aggiornare NetLab con l'esercizio 03

Questo foglio aggiunge l'esercizio 03 (accoppiamento e DIP) sopra il laboratorio che hai già in

`C:\sviluppo\source\repos\net-lab`

Lo zip contiene **solo i file nuovi o aggiornati** dell'03. Non sovrascrive le tue soluzioni degli esercizi 01 e 02 (`Previsioni01.cs`, `Statistiche.cs`, `CopieListe.cs`, `Cache.cs`, `Prodotto.cs`, `Prezzo.cs`, i file dell'esercizio 02, ecc.).

Apri **Windows PowerShell** e incolla i comandi un blocco alla volta. Regola il percorso dello zip se l'hai salvato altrove.

---

## 1. Chiudi Visual Studio (o Rider / VS Code)

Così i file del progetto non sono in uso mentre li copi.

## 2. Estrai lo zip sopra la cartella del repository

```powershell
$zip  = "$env:USERPROFILE\Downloads\NetLab-esercizio-03.zip"
$repo = "C:\sviluppo\source\repos\net-lab"
Expand-Archive -Path $zip -DestinationPath $repo -Force
```

Dopo l'estrazione devi vedere, tra gli altri:

- `Esercizi\03-accoppiamento-dip\traccia.md`
- `src\NetLab\Esercizio03\`
- `src\NetLab\Dominio\Ordine.cs` (file **nuovo**, non sostituisce `Prezzo.cs` / `Prodotto.cs`)
- `tests\NetLab.Tests\Esercizio03\`

`AGGIORNA-03.md` (questo foglio) può restare nella cartella come promemoria: **non** è obbligatorio metterlo nel commit.

## 3. File condivisi toccati da questo aggiornamento

Sono modifiche **additive**, ma conviene saperlo se avevi cambiato gli stessi file a mano:

| File | Che cosa cambia |
|---|---|
| `README.md` | L'esercizio 03 risulta **Pronto**; l'albero delle cartelle include `Esercizio03` e `Ordine`. |
| `tests\NetLab.Tests\NetLab.Tests.csproj` | Aggiunto il pacchetto `Microsoft.Extensions.TimeProvider.Testing` (11.0.1), serve per `FakeTimeProvider`. |
| `tests\NetLab.Tests\Infrastruttura\Verifica.cs` | Aggiunte solo le costanti `Traccia03` e `Previsioni03` (i test 01 e 02 restano com'erano). |
| `Esercizi\03-accoppiamento-dip\README.md` | Il segnaposto è sostituito da un puntatore alla traccia. |

Se Visual Studio ti chiede di ripristinare i pacchetti, accetta. Da riga di comando basta il `dotnet test` del punto successivo (`restore` parte da solo).

## 4. Verifica

```powershell
cd C:\sviluppo\source\repos\net-lab
dotnet test --filter "FullyQualifiedName~Esercizio03"
```

All'inizio è **normale** vedere i test dell'03 quasi tutti rossi (**10 falliti, 2 già verdi, su 12 totali**). Diventano verdi quando completi la traccia. I dettagli sono in `Esercizi\03-accoppiamento-dip\traccia.md`.

I test degli esercizi 01 e 02 non vengono toccati da questo zip: restano nello stato in cui li avevi lasciati (compresa la parte C dell'01, se la stai ancora facendo).

Riapri la solution `NetLab.sln`.

## 5. Quando hai finito l'esercizio: add, commit, push

Controlla con `git status` che non siano finiti nel commit file dell'01 o del 02 che non intendevi modificare.

```powershell
cd C:\sviluppo\source\repos\net-lab

git add README.md `
  Esercizi/03-accoppiamento-dip `
  src/NetLab/Dominio/Ordine.cs `
  src/NetLab/Esercizio03 `
  tests/NetLab.Tests/Esercizio03 `
  tests/NetLab.Tests/NetLab.Tests.csproj `
  tests/NetLab.Tests/Infrastruttura/Verifica.cs

git status
git commit -m "Esercizio 03"
git push
```
