# Colloquio .NET Lab

Laboratorio di esercizi C# / .NET che **cresce insieme al piano di studio** (dicembre 2026 – inizio gennaio 2027) in preparazione al colloquio Senior .NET / Integration Developer.

Ogni esercizio dura 10–15 minuti, si fa alla fine di un blocco di teoria e **riusa i tipi degli esercizi precedenti**: il dominio è un piccolo **catalogo prodotti e ordini** (`Prezzo`, `Prodotto`, poi `Ordine`, `RigaOrdine`, …) che si arricchisce settimana dopo settimana.

## Requisiti

- **.NET SDK 9** (va bene anche uno più recente: `global.json` accetta major successivi). Verifica con `dotnet --list-sdks`.
- Un IDE a scelta: Visual Studio 2022, Rider o VS Code con C# Dev Kit.

> Il progetto punta a `net9.0`. Se sul tuo PC hai solo .NET 8, cambia `TargetFramework` in `net8.0` nei due `.csproj` e la `version` in `global.json`. Se hai .NET 10 (l'LTS attuale), puoi passare a `net10.0`.

## Aprire e lanciare

```bash
cd colloquio-net-lab
dotnet test                                            # tutti i test
dotnet test --filter "FullyQualifiedName~Esercizio01"  # solo un esercizio
```

In Visual Studio / Rider apri `ColloquioNetLab.sln` e usa il Test Explorer.

**I test rossi sono voluti.** Ogni esercizio parte con test che falliscono e con messaggi in italiano che dicono cosa manca ("Previsione non ancora compilata…", "…non è ancora implementato: cerca il TODO…"). L'esercizio è finito quando i suoi test sono verdi.

## Struttura

```
colloquio-net-lab/
├── ColloquioNetLab.sln
├── global.json                 # versione SDK
├── Directory.Build.props       # impostazioni comuni (nullable, LangVersion…)
├── Esercizi/                   # le tracce: una cartella per esercizio
│   ├── 01-tipi-valore-riferimento/traccia.md
│   └── 02-…/README.md          # segnaposto degli esercizi futuri
├── src/ColloquioNetLab/        # codice (class library)
│   ├── Dominio/                # tipi condivisi che crescono: Prezzo, Prodotto, …
│   └── Esercizio01/            # codice di partenza con i TODO
└── tests/ColloquioNetLab.Tests/  # test xUnit
    ├── Infrastruttura/         # helper per messaggi didattici
    └── Esercizio01/
```

Ogni traccia (`traccia.md`) contiene: obiettivo, cosa implementare, criteri di verifica, collegamento alla teoria e domande da colloquio.

## Mappa esercizi ↔ piano di studio

Il venerdì è giorno di ripasso: insieme al ripasso arriva il materiale per il weekend (studio offline).

| # | Esercizio | Quando | Stato |
|---|---|---|---|
| 01 | Tipi valore/riferimento, boxing, generics, shallow/deep copy | 1 dic | **Pronto** |
| 02 | Pilastri OOP, classe astratta vs interfaccia, `sealed` | 2–3 dic | in arrivo |
| 03 | Accoppiamento e Dependency Inversion | 3 dic | in arrivo |
| 04 | DI: lifetimes e captive dependency | ven 4 dic | in arrivo |
| 05 | static vs Singleton (`Lazy<T>`) vs Singleton della DI | weekend 5–6 dic | in arrivo |
| 06 | `Task.WhenAll` vs `Parallel.ForEachAsync` | weekend 5–6 dic | in arrivo |
| 07 | EF Core: le basi | weekend 5–6 dic | in arrivo |
| 08 | async/await e `CancellationToken` | 7–8 dic | in arrivo |
| 09 | Thread safety (la `Cache<T>` dell'01 diventa thread-safe) | 9 dic | in arrivo |
| 10 | EF Core avanzato | 10 dic | in arrivo |
| 11 | LINQ: `IEnumerable` vs `IQueryable` | ven 11 dic | in arrivo |
| 12 | SOLID e design pattern | 14–15 dic | in arrivo |
| 13 | API REST e idempotenza | 16 dic | in arrivo |
| 14 | PostgreSQL | 17 dic | in arrivo |
| 15 | Test e CI | ven 18 dic | in arrivo |
| 16 | SOAP, WSDL e XSD | 21–24 dic (settimana leggera) | in arrivo |
| 17 | OAuth2 e JWT | 26–27 dic (settimana leggera) | in arrivo |
| 18 | Retry e circuit breaker | 28–29 dic | in arrivo |
| 19 | Pattern Outbox | 30 dic | in arrivo |
| 20 | Logging strutturato | 31 dic | in arrivo |
| 21 | Simulazione finale end-to-end | 1–3 gen | in arrivo |

Il weekend 5–6 dicembre prevede anche il ripasso orale. Ogni cartella in `Esercizi/` ha già una riga di descrizione. Il codice arriva quando ci si arriva con la teoria.

## Convenzioni Git suggerite

Il repository è anche un'occasione per esercitarsi con Git.

- **Un branch per esercizio**, poi merge su `main` quando i test sono verdi:
  ```bash
  git switch -c esercizio-01
  # … lavori, piccoli commit …
  git switch main
  git merge --no-ff esercizio-01
  ```
  In alternativa, se preferisci restare semplice: tutto su `main`, **almeno un commit per esercizio**.
- **Messaggi di commit** brevi, all'imperativo, con il prefisso dell'esercizio:
  - `esercizio 01: previsioni parte A`
  - `esercizio 01: shallow e deep copy della lista prodotti`
  - `esercizio 09: cache thread-safe con ConcurrentDictionary`
  Se ti piace lo stile *Conventional Commits*: `feat(es01): …`, `test(es01): …`, `docs: …`.
- **Tag** a fine esercizio, comodi per ritrovare lo stato del codice: `git tag es01-fatto`.
- Quando arriva un nuovo esercizio, i file nuovi vanno **aggiunti** al repo senza toccare le tue soluzioni precedenti.
- `bin/` e `obj/` sono già esclusi dal `.gitignore`.

## Caricarlo sul tuo Git

```bash
cd colloquio-net-lab
git init -b main
git add .
git commit -m "setup: struttura del laboratorio ed esercizio 01"
# crea un repository VUOTO sul tuo servizio Git (senza README né .gitignore), poi:
git remote add origin <URL-del-tuo-repository>
git push -u origin main
```
