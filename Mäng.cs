namespace SnakeGame;

public class Mäng
{
    private const int Laius = 30;
    private const int Kõrgus = 20;

    // Kiiruse piirid millisekundites
    private const int AlgusKiirus = 150;
    private const int MinKiirus = 50;

    public void Käivita()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.CursorVisible = false;
        Console.SetWindowSize(Laius * Renderer.RakuLaius + 2, Kõrgus + Renderer.YNihe + 2);
        Console.SetBufferSize(Laius * Renderer.RakuLaius + 2, Kõrgus + Renderer.YNihe + 2);

        Menu menu = new();

        while (true)
        {
            // Näitame menüüd ja saame valitud kiiruse
            var (mängi, algusKiirus) = menu.Näita();
            if (!mängi) break;

            bool taaskäivita = MängiRing(algusKiirus);

            if (taaskäivita)
            {
                ConsoleKeyInfo k;
                do { k = Console.ReadKey(true); }
                while (k.Key != ConsoleKey.R && k.Key != ConsoleKey.Escape);

                // R – tagasi menüüsse, Escape – välju
                if (k.Key == ConsoleKey.Escape) break;
                // R jätkab while-tsüklit ja näitab menüüd uuesti
            }
            else
            {
                break;
            }
        }

        Console.Clear();
        Console.ResetColor();
    }

    // Arvutab kiirustaseme 1-5 skoori põhjal (kuvamiseks tärnidena)
    private static int ArvetaKiirustase(int skoor)
    {
        if (skoor < 50) return 1;
        if (skoor < 100) return 2;
        if (skoor < 150) return 3;
        if (skoor < 200) return 4;
        return 5;
    }

    // Arvutab tegeliku viivituse ms (mida suurem skoor, seda väiksem arv)
    private static int ArvetaKiirus(int skoor, int algusKiirus)
    {
        // Iga 50 punkti eest kiireneb 20ms, miinimum MinKiirus
        int vähendus = (skoor / 50) * 20;
        return Math.Max(MinKiirus, algusKiirus - vähendus);
    }

    private void SalvestaSkoor(int laius, int kõrgus, int skoor)
    {
        // Küsime nime ekraani allosas
        Console.CursorVisible = true;
        Console.SetCursorPosition(0, kõrgus + Renderer.YNihe + 1);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(" Sisesta oma nimi: ");
        Console.ForegroundColor = ConsoleColor.White;
        string nimi = Console.ReadLine() ?? "Anonüümne";
        if (string.IsNullOrWhiteSpace(nimi)) nimi = "Anonüümne";
        Console.CursorVisible = false;

        Edetabel.Salvesta(nimi, skoor);
        Edetabel.KuvaEdetabel(laius, kõrgus);

        // Ootame R või Escape
        Console.SetCursorPosition(0, kõrgus + Renderer.YNihe + 1);
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write(" [R] Uuesti  [Esc] Välju     ");
        Console.ResetColor();
    }

    private void Paus(int laius, int kõrgus)
    {
        Renderer.KuvaPaus(laius, kõrgus);

        // Ootame kuni P vajutatakse uuesti
        ConsoleKey klahv;
        do { klahv = Console.ReadKey(true).Key; }
        while (klahv != ConsoleKey.P && klahv != ConsoleKey.Escape);

        // Puhastame pausi ekraani ja joonistame välja uuesti
        Renderer.KustutaPaus(laius, kõrgus);
    }

    private bool MängiRing(int algusKiirus)
    {
        Console.Clear();
        Renderer.JoonistaRaam(Laius, Kõrgus);
        Renderer.JoonistaVäli(Laius, Kõrgus);

        Uss uss = new(Laius / 2, Kõrgus / 2, 4);
        Toit toit = new(Laius, Kõrgus);

        int skoor = 0;

        Renderer.UuendaSkoor(Laius, skoor, ArvetaKiirustase(skoor));

        while (true)
        {
            // 1. Sisendi lugemine
            if (Console.KeyAvailable)
            {
                var klahv = Console.ReadKey(true);
                switch (klahv.Key)
                {
                    case ConsoleKey.UpArrow when uss.PraeguneSuund != Suund.Alla:
                        uss.PraeguneSuund = Suund.Üles; break;
                    case ConsoleKey.DownArrow when uss.PraeguneSuund != Suund.Üles:
                        uss.PraeguneSuund = Suund.Alla; break;
                    case ConsoleKey.LeftArrow when uss.PraeguneSuund != Suund.Paremale:
                        uss.PraeguneSuund = Suund.Vasakule; break;
                    case ConsoleKey.RightArrow when uss.PraeguneSuund != Suund.Vasakule:
                        uss.PraeguneSuund = Suund.Paremale; break;
                    case ConsoleKey.P:
                        Paus(Laius, Kõrgus);
                        break;
                    case ConsoleKey.Escape:
                        return false;
                }
            }

            // 2. Arvutame järgmise pea asukoha
            Punkt pea = uss.HangiPea();
            int järgX = pea.X, järgY = pea.Y;

            switch (uss.PraeguneSuund)
            {
                case Suund.Paremale: järgX++; break;
                case Suund.Vasakule: järgX--; break;
                case Suund.Alla: järgY++; break;
                case Suund.Üles: järgY--; break;
            }

            bool sööb = järgX == toit.Asukoht.X && järgY == toit.Asukoht.Y;

            // 3. Liigutame ussi
            uss.Liigu(kasva: sööb);

            // 4. Toidu söömine
            if (sööb)
            {
                skoor += 10;
                toit.LooUusToit();
                // Uuendame skoori ja kiirust korraga
                Renderer.UuendaSkoor(Laius, skoor, ArvetaKiirustase(skoor));
            }

            // 5. Kontrollime kokkupõrkeid
            pea = uss.HangiPea();
            bool seinaViga = pea.X <= 0 || pea.X >= Laius - 1 ||
                             pea.Y <= 0 || pea.Y >= Kõrgus - 1;
            bool enesHammustus = uss.HammustiEnnast();

            if (seinaViga || enesHammustus)
            {
                KaotusePõhjus põhjus = enesHammustus
                    ? KaotusePõhjus.Enese
                    : KaotusePõhjus.Sein;
                Renderer.KuvaGameOver(Laius, Kõrgus, skoor, põhjus);
                SalvestaSkoor(Laius, Kõrgus, skoor);
                return true;
            }

            // 6. Kiirus arvutatakse igal sammul skoori põhjal
            Thread.Sleep(ArvetaKiirus(skoor, algusKiirus));
        }
    }
}