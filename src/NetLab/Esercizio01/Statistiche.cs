using System.Collections;

namespace NetLab.Esercizio01;

/// <summary>PARTE B – Evitare il boxing.</summary>
public static class Statistiche
{
    /// <summary>
    /// Versione "anni 2003": ArrayList contiene object, quindi ogni int aggiunto viene BOXATO
    /// e ogni lettura richiede un UNBOXING. Già implementata, serve come confronto.
    /// </summary>
    public static int SommaConArrayList(IEnumerable<int> valori)
    {
        var lista = new ArrayList();
        foreach (var v in valori)
            lista.Add(v);              // boxing a ogni Add

        int somma = 0;
        foreach (object o in lista)
            somma += (int)o;           // unboxing a ogni lettura
        return somma;
    }

    /// <summary>
    /// Somma gli elementi di una List&lt;int&gt; SENZA alcuna allocazione sull'heap
    /// (quindi senza boxing). Il test misura i byte allocati: devono essere 0.
    /// </summary>
    public static int SommaSenzaBoxing(List<int> valori)
    {
        // TODO Esercizio 01 – parte B.
        // Suggerimento: un semplice foreach su List<int> va benissimo. Perché?
        // Domanda extra: cosa succederebbe se il parametro fosse IEnumerable<int> invece di List<int>?
        //throw new NotImplementedException("TODO Esercizio 01 – parte B: implementa Statistiche.SommaSenzaBoxing");
        int somma = 0;
        foreach (var item in valori)
        {
            somma += item;
        }
        return somma;
    }
}
