# Esercizio 01 – Tipi valore e tipi riferimento

**Quando:** dopo la sessione del 1° dicembre · **Tempo:** 10–15 minuti (le parti D ed E si possono fare anche nel weekend)
**Teoria collegata:** dispensa "Tipi valore e riferimento" (stack/heap, boxing, generics, shallow/deep copy) e dispensa 01 (campi static).

## Obiettivo

Verificare *con il codice* quello che abbiamo visto a parole:

- assegnare o passare una `struct` **copia i dati**, una `class` **copia il riferimento**;
- il boxing **alloca** un oggetto sull'heap (e si può misurare);
- un campo `static` in una classe generica esiste **una volta per ogni tipo chiuso**;
- "clonare" una `List<T>` può voler dire tre cose diverse: alias, shallow copy, deep copy.

## Dove si lavora

| File | Cosa fare |
|---|---|
| `src/ColloquioNetLab/Esercizio01/Snippets01.cs` | **Solo leggere**, non modificare |
| `src/ColloquioNetLab/Esercizio01/Previsioni01.cs` | Parte A: scrivi le tue previsioni |
| `src/ColloquioNetLab/Esercizio01/Statistiche.cs` | Parte B: `SommaSenzaBoxing` |
| `src/ColloquioNetLab/Dominio/Prodotto.cs` | Parte C: `Clona()` |
| `src/ColloquioNetLab/Esercizio01/CopieListe.cs` | Parte C: `CopiaShallow`, `CopiaDeep` |
| `src/ColloquioNetLab/Esercizio01/Cache.cs` | Parte D: `Imposta`, `ProvaOttenere` |
| `src/ColloquioNetLab/Dominio/Prezzo.cs` | Parte E (bonus): `IEquatable<Prezzo>` |

I test sono in `tests/ColloquioNetLab.Tests/Esercizio01/`. All'inizio sono **quasi tutti rossi apposta** (20 su 23): diventano verdi man mano che completi le parti. I 3 già verdi sono dimostrazioni da leggere.

Per lanciare solo i test di questo esercizio:

```bash
dotnet test --filter "FullyQualifiedName~Esercizio01"
```

## Parte A – Previsioni (5 minuti)

Leggi i 10 metodi di `Snippets01.cs`. **Senza eseguirli**, scrivi in `Previsioni01.cs` il valore che restituiranno, e accanto, in un commento, il *perché* in una riga (è la frase da colloquio).

Gli snippet coprono: assegnazione di struct e di class, passaggio a metodo (per valore, con `ref`, riassegnando il parametro), struct letta da una proprietà, array, numero di boxing, campo static in una classe generica.

Se una previsione è sbagliata, il test **non ti dà la risposta**: ti dà un suggerimento. Correggi e rilancia.

*Criterio di verifica:* tutti i test `A_PrevisioniTests` verdi, e per ognuno sai spiegare il perché.

## Parte B – Somma senza boxing (2 minuti)

`SommaConArrayList` è già scritta e fa un boxing per ogni elemento (il test `ArrayList_alloca_perche_fa_boxing` lo dimostra misurando i byte allocati).
Implementa `SommaSenzaBoxing(List<int>)`: il test misura le allocazioni e pretende **0 byte**.

*Domanda extra:* se il parametro fosse `IEnumerable<int>`, il `foreach` allocherebbe? (Pista: l'enumeratore di `List<T>` è una `struct`; dietro un'interfaccia…)

## Parte C – Alias, shallow copy, deep copy (5 minuti)

È il caso di "clonare una lista" di tre anni fa.

1. Leggi `CopieListe.Alias` e il test `Alias_non_e_una_copia` (già verde): è il "clone" sbagliato.
2. Implementa `CopiaShallow`: nuova lista, **stessi** oggetti `Prodotto`.
3. Implementa `Prodotto.Clona()`: nuovo `Prodotto` con una **nuova** lista `Etichette`.
   Chiediti: `Prezzo` va clonato? E le `string`?
4. Implementa `CopiaDeep` usando `Clona()`.
5. Leggi `Con_un_tipo_valore_la_shallow_copy_basta`, e in particolare la riga commentata che non compila (CS1612).

*Criterio di verifica:* test `C_CopieListeTests` verdi; sai dire a voce la differenza tra le tre copie.

## Parte D – `Cache<T>` e static per tipo chiuso (3 minuti)

Implementa `Imposta` e `ProvaOttenere`. `Imposta` deve anche incrementare il contatore **static** `InserimentiTotali`.
I test verificano che il contatore sia condiviso tra istanze di `Cache<int>`, ma separato da quello di `Cache<string>`.

*Nota:* i test della cache sono tutti nella stessa classe, quindi xUnit li esegue in sequenza. Prova a chiederti perché sarebbe un problema eseguirli in parallelo: è l'aggancio alla sessione sulla thread safety, dove renderemo questa cache thread-safe (esercizio 09).

## Parte E – Bonus: `IEquatable<Prezzo>`

Fai implementare a `Prezzo` l'interfaccia `IEquatable<Prezzo>` (ricordati anche `Equals(object?)` e `GetHashCode()`).
Domanda: perché per una `struct` conviene `IEquatable<T>` invece di affidarsi a `Equals(object)`?

## Domande da colloquio collegate

1. Che differenza c'è tra passare una `class` a un metodo e passarla con `ref`? (snippet A5 e A6)
2. Perché `prodotto.Prezzo.Importo = 5` non compila se `Prezzo` è una struct esposta come proprietà? (snippet A7)
3. Quando sceglieresti una `struct` invece di una `class`? (piccola, immutabile, semantica di valore)

## Quando hai finito

```bash
git add .
git commit -m "esercizio 01: tipi valore e riferimento"
```

Nell'esercizio 02 `Prezzo` e `Prodotto` cresceranno: `Prezzo` diventerà immutabile e arriveranno gli sconti.
