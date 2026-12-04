# Esercizio 02 – Pilastri OOP, classe astratta vs interfaccia

**Quando:** dopo la sessione del 2 dicembre · **Tempo:** 10–15 minuti
**Teoria collegata:** i quattro pilastri dell'OOP (incapsulamento, ereditarietà, polimorfismo, astrazione), `override` vs `new`, composizione vs ereditarietà, classe astratta vs interfaccia, `sealed`.

## Obiettivo

Verificare *con il codice* quello che abbiamo visto a parole:

- `override` sostituisce un metodo `virtual` e vale anche se il riferimento è del tipo base; `new` **nasconde** il metodo e vale solo se il riferimento è del tipo derivato;
- un invariante si protegge con l'**incapsulamento**: il carrello non deve mai avere una quantità negativa;
- il carrello **ha** uno sconto (`IScontoStrategia`), non **è** uno sconto: è composizione, non ereditarietà;
- la classe astratta porta la **logica condivisa**, l'interfaccia è solo il **contratto**; una classe `sealed` non si può ulteriormente estendere.

`Prezzo` e `Prodotto` dell'esercizio 01 restano com'è (anche se `Prezzo` è ancora mutabile: lo renderemo immutabile più avanti, senza rompere i test dell'01). Qui il dominio cresce con `Carrello`, `RigaCarrello` e le strategie di sconto.

## Dove si lavora

| File | Cosa fare |
|---|---|
| `src/NetLab/Esercizio02/Snippets02.cs` | **Solo leggere**, non modificare |
| `src/NetLab/Esercizio02/Previsioni02.cs` | Parte A: scrivi le tue previsioni |
| `src/NetLab/Dominio/Carrello.cs` | Parte B: `Aggiungi`, `Rimuovi` |
| `src/NetLab/Dominio/ScontoPercentuale.cs` | Parte C: `Calcola` |
| `src/NetLab/Dominio/ScontoFisso.cs` | Parte C: `Calcola` |
| `src/NetLab/Dominio/ScontoBase.cs` | Parte D: `Applica` (tetto a zero) |

Da **leggere** (già pronti, sono esempi di teoria applicata):

- `IScontoStrategia.cs` — il contratto;
- `ScontoNullo.cs` — implementa l'interfaccia *senza* passare dalla classe astratta;
- `RigaCarrello.cs` e le proprietà `Righe` / `Subtotale` / `Totale` / `ImpostaSconto` di `Carrello`.

I test sono in `tests/NetLab.Tests/Esercizio02/`. All'inizio sono **quasi tutti rossi apposta** (18 su 21): diventano verdi man mano che completi le parti. I 3 già verdi sono dimostrazioni da leggere.

Per lanciare solo i test di questo esercizio:

```bash
dotnet test --filter "FullyQualifiedName~Esercizio02"
```

## Parte A – Previsioni: `override` vs `new` (4 minuti)

Leggi i 6 metodi di `Snippets02.cs` e le tre classi `Voce`, `VoceInOfferta`, `VoceEsaurita`. **Senza eseguirli**, scrivi in `Previsioni02.cs` la stringa che restituiranno, e accanto, in un commento, il *perché* in una riga.

Punto chiave da tenere a mente:

- `override` entra nella catena virtuale: conta il **tipo a runtime**;
- `new` nasconde il metodo: conta il **tipo dichiarato** del riferimento;
- se un metodo della classe base chiama un metodo `virtual`, parte l'`override` della derivata… ma **non** una versione nascosta con `new`.

Se una previsione è sbagliata, il test **non ti dà la risposta**: ti dà un suggerimento. Correggi e rilancia.

*Criterio di verifica:* tutti i test `A_PrevisioniTests` verdi, e per ognuno sai spiegare il perché.

## Parte B – Incapsulamento e invariante del carrello (5 minuti)

Implementa `Carrello.Aggiungi` e `Carrello.Rimuovi`.

Regole (sono anche nei commenti XML e nei test):

1. quantità ≤ 0 → `ArgumentOutOfRangeException`; prodotto null → `ArgumentNullException`; codice vuoto → `ArgumentException`;
2. due `Aggiungi` con lo stesso `Codice` **accumulano** sulla stessa riga (non crearne una seconda);
3. `Rimuovi` di tutti i pezzi di una riga **cancella** la riga;
4. se si chiede di togliere più pezzi di quelli presenti, o un prodotto che non c'è → `InvalidOperationException`, e la quantità **non deve cambiare**. Questo è l'invariante: *la quantità non scende mai sotto zero*. Lancia **prima** di modificare la riga.

`Righe` è già esposta come `IReadOnlyList` (non la `List` interna): è un esempio pronto di incapsulamento. `Subtotale` e `Totale` sono già implementati.

*Criterio di verifica:* tutti i test `B_CarrelloTests` verdi. Il test sul carrello vuoto è già verde: leggilo.

## Parte C – Interfaccia e composizione (3 minuti)

Implementa `ScontoPercentuale.Calcola` e `ScontoFisso.Calcola`.

- `new ScontoPercentuale(10)` toglie il **10%**: su 100 EUR deve restare 90 EUR (stessa valuta);
- `new ScontoFisso(7)` toglie 7: su 20 EUR deve restare 13 EUR.

Non occuparti del caso "sconto più grande del subtotale": lo fa `ScontoBase.Applica` nella parte D.

Guarda come `Carrello` usa lo sconto: lo riceve nel costruttore e in `ImpostaSconto`, poi `Totale()` chiama `_sconto.Applica(...)`. Il carrello **ha** uno sconto, non lo eredita. Puoi cambiare strategia a runtime senza toccare `Carrello`: è composizione (e, in anteprima, il pattern Strategy che rivedremo nell'esercizio 12).

`ScontoNullo` è già pronto e il suo test è già verde: implementa l'interfaccia direttamente, senza ereditare da `ScontoBase`. Serve a mostrare che l'interfaccia è il contratto, la classe astratta è solo un aiuto quando c'è logica da condividere.

*Criterio di verifica:* tutti i test `C_ScontoComposizioneTests` verdi.

## Parte D – Classe astratta e `sealed` (2 minuti)

Implementa `ScontoBase.Applica`:

1. chiama `Calcola(subtotale)`;
2. se l'importo calcolato è negativo, restituisci un `Prezzo` a **0** nella stessa valuta del subtotale;
3. altrimenti restituisci il prezzo calcolato.

Un test crea una piccola sottoclasse *solo nei test* che calcola volutamente `-10`: deve uscire `0`. Così si verifica la logica condivisa, indipendentemente da come hai scritto `ScontoFisso`. Un secondo test controlla il caso reale: `ScontoFisso(50)` su 30 EUR deve dare 0, non `-20`.

`ScontoPercentuale`, `ScontoFisso` e `ScontoNullo` sono `sealed`. Il test sulla gerarchia è già verde: aprilo e confrontalo con la teoria (interfaccia, astratta, sealed, e "il carrello non è uno sconto").

*Criterio di verifica:* tutti i test `D_AstrattaESealedTests` verdi.

## Domande da colloquio collegate

1. Che differenza c'è tra `override` e `new`? Cosa succede se chiami il metodo attraverso un riferimento al tipo base? (snippet A1, A2, A5)
2. Se un metodo della classe base chiama un metodo `virtual`, parte l'`override` della derivata? E se la derivata ha usato `new`? (snippet A4, A6)
3. Perché `Carrello` non eredita da `ScontoBase`? Quando sceglieresti la composizione invece dell'ereditarietà?
4. Che differenza c'è tra un'interfaccia e una classe astratta? Perché `ScontoNullo` implementa `IScontoStrategia` senza passare da `ScontoBase`?
5. A cosa serve `sealed`?

## Quando hai finito

```bash
git add README.md Esercizi/02-pilastri-oop-abstract-interface src/NetLab/Dominio/Carrello.cs src/NetLab/Dominio/RigaCarrello.cs src/NetLab/Dominio/IScontoStrategia.cs src/NetLab/Dominio/ScontoBase.cs src/NetLab/Dominio/ScontoPercentuale.cs src/NetLab/Dominio/ScontoFisso.cs src/NetLab/Dominio/ScontoNullo.cs src/NetLab/Esercizio02 tests/NetLab.Tests/Esercizio02 tests/NetLab.Tests/Infrastruttura/Verifica.cs
git commit -m "Esercizio 02: OOP"
git push
```

(Se stai ancora passando dalla cartella/progetto `colloquio-net-lab` / `ColloquioNetLab`, i passi completi sono nel foglio `RINOMINA-E-AGGIORNA.md` che accompagna lo zip.)

Nell'esercizio 03 useremo di nuovo un'interfaccia per disaccoppiare un servizio da un repository (Dependency Inversion): stessa idea del carrello che dipende da `IScontoStrategia`, non da una classe concreta.
