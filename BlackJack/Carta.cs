namespace BlackJack;

public class Carta
{
    private Pinta Pinta { get; set; }
    private Valor Valor { get; set; }

    public Carta(Pinta pinta, Valor valor) 
    {
        this.Pinta = pinta;
        this.Valor = valor;
    }

    public override string ToString() {
        return $"{this.Valor} {this.Pinta}";
    }
}

public enum Pinta 
{
    Picas,
    Treboles,
    Diamantes,
    Corazones
}

public enum Valor 
{ 
    Uno,
    Dos,
    Tres,
    Cuatro,
    Cinco,
    Seis,
    Siete,
    Ocho,
    Nueve,
    J,
    Q,
    K,
    A  
}