namespace BlackJack;

public class Baraja 
{
    public List<Carta> Cartas { get; set; }

    public Baraja() 
    {
        this.Cartas = Enum.GetValues<Pinta>()
            .SelectMany(pinta => Enum.GetValues<Valor>(),
                (pinta, valor) => new Carta(pinta, valor))
            .ToList();
    }

    public override string ToString() 
    {
        return string.Join("\n", this.Cartas);
    }   
}