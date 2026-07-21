namespace BlackJack;

using System;
using System.Runtime.InteropServices;

public class Dealer 
{
    public void MezclarZapato(Zapato zapato) 
    {
        Span<Carta> cartas = CollectionsMarshal.AsSpan(zapato.Cartas);
        Random.Shared.Shuffle<Carta>(cartas);
    }
}