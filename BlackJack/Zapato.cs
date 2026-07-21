namespace BlackJack;

using System.Linq;

public class Zapato 
{
    public List<Baraja> Barajas { get; set; }
    public List<Carta> Cartas { get; set; }

    public Zapato(int numeroBarajas) 
    {
        this.Barajas = Enumerable.Range(0, numeroBarajas).Select(_ => new Baraja()).ToList();
        this.Cartas = this.Barajas.SelectMany(baraja => baraja.Cartas).ToList();
    }

    public override string ToString() 
    {
        return string.Join("\n", this.Cartas);
    }
}