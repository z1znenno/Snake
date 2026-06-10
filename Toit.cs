namespace SnakeGame;

public class Toit
{
    private Random rnd = new();
    private int laius;
    private int kõrgus;

    public Punkt Asukoht { get; private set; }

    public Toit(int laius, int kõrgus)
    {
        this.laius = laius;
        this.kõrgus = kõrgus;
        Asukoht = new Punkt(0, 0); // ajutine, kohe üle kirjutatakse
        LooUusToit();
    }

    public void LooUusToit()
    {
        Asukoht = new Punkt(
            rnd.Next(1, laius - 1),
            rnd.Next(1, kõrgus - 1)
        );
        Renderer.JoonistaRakk(Asukoht.X, Asukoht.Y, ConsoleColor.Yellow, "██");
    }
}
