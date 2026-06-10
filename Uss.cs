namespace SnakeGame;

public class Uss
{
    private List<Punkt> keha = new();
    public Suund PraeguneSuund { get; set; } = Suund.Paremale;
    public int Pikkus => keha.Count;

    public Uss(int algX, int algY, int pikkus)
    {
        for (int i = 0; i < pikkus; i++)
            keha.Add(new Punkt(algX - i, algY));

        for (int i = 0; i < keha.Count; i++)
            JoonistaOsa(i);
    }

    private void JoonistaOsa(int indeks)
    {
        var p = keha[indeks];
        if (indeks == 0)
            Renderer.JoonistaRakk(p.X, p.Y, ConsoleColor.Black, "▓▓");
        else
            Renderer.JoonistaRakk(p.X, p.Y, ConsoleColor.Red, "░░");
    }

    public void Liigu(bool kasva = false)
    {
        Punkt pea = keha.First();
        Punkt uusPea = new(pea.X, pea.Y);

        switch (PraeguneSuund)
        {
            case Suund.Paremale: uusPea.X++; break;
            case Suund.Vasakule: uusPea.X--; break;
            case Suund.Alla:     uusPea.Y++; break;
            case Suund.Üles:     uusPea.Y--; break;
        }

        keha.Insert(0, uusPea);

        // Vana pea muutub kehaks
        Renderer.JoonistaRakk(pea.X, pea.Y, ConsoleColor.Red, "░░");

        // Uus pea
        Renderer.JoonistaRakk(uusPea.X, uusPea.Y, ConsoleColor.Black, "▓▓");

        if (!kasva)
        {
            Punkt saba = keha.Last();
            Renderer.KustutaRakk(saba.X, saba.Y);
            keha.RemoveAt(keha.Count - 1);
        }
    }

    public Punkt HangiPea() => keha.First();

    public bool HammustiEnnast()
    {
        var pea = keha.First();
        return keha.Skip(1).Any(p => p.VõrdubAsukoht(pea));
    }
}
