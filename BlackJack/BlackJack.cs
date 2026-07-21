namespace BlackJack;

using System.Collections.Generic;
using System.Linq;

public class BlackJack 
{
    private int NumeroBarajas = 8;

    private Zapato Zapato { get; set; }
    private Dealer Dealer { get; set; }

    public BlackJack() 
    {
        this.Zapato = new Zapato(NumeroBarajas);
        this.Dealer = new Dealer();
    }
}