namespace SnakeGame;

public static class Edetabel
{
    private const string FailiTee = "skoorid.txt";
    private const int TopArv = 5;

    public static void Salvesta(string nimi, int skoor)
    {
        File.AppendAllLines(FailiTee, new[] { $"{nimi};{skoor}" });
    }

    // Tagastab TOP 5 sorteeritult
    public static List<(string Nimi, int Skoor)> LaadTop()
    {
        if (!File.Exists(FailiTee))
            return new List<(string, int)>();

        return File.ReadAllLines(FailiTee)
            .Where(rida => rida.Contains(';'))
            .Select(rida =>
            {
                var osad = rida.Split(';');
                return (Nimi: osad[0], Skoor: int.Parse(osad[1]));
            })
            .OrderByDescending(x => x.Skoor)
            .Take(TopArv)
            .ToList();
    }

    public static void KuvaEdetabel(int laius, int kõrgus)
    {
        var top = LaadTop();

        // Taust
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        for (int y = 0; y < kõrgus; y++)
        {
            Console.SetCursorPosition(1, y + Renderer.YNihe);
            Console.Write(new string(' ', laius * Renderer.RakuLaius));
        }

        // Raam
        int kastLaius = 30;
        int kastKõrgus = TopArv + 4; // päis + TOP5 + alumine
        int startX = (laius * Renderer.RakuLaius - kastLaius) / 2 + 1;
        int startY = kõrgus / 2 - kastKõrgus / 2 + Renderer.YNihe;

        void KirjutaRida(int y, string tekst, ConsoleColor värv)
        {
            Console.SetCursorPosition(startX, startY + y);
            Console.ForegroundColor = värv;
            Console.BackgroundColor = ConsoleColor.DarkGreen;
            Console.Write(tekst.PadRight(kastLaius));
        }

        KirjutaRida(0, "╔" + new string('═', kastLaius - 2) + "╗", ConsoleColor.Yellow);
        KirjutaRida(1, "║       🏆  TOP 5  EDETABEL       ║", ConsoleColor.Yellow);
        KirjutaRida(2, "╠" + new string('═', kastLaius - 2) + "╣", ConsoleColor.Yellow);

        if (top.Count == 0)
        {
            KirjutaRida(3, "║       Veel pole tulemusi!       ║", ConsoleColor.Gray);
        }
        else
        {
            string[] medalid = { "🥇", "🥈", "🥉", "4.", "5." };
            for (int i = 0; i < top.Count; i++)
            {
                string rida = $"║  {medalid[i]}  {top[i].Nimi,-12}  {top[i].Skoor,6} punkti  ║";
                ConsoleColor värv = i == 0 ? ConsoleColor.Yellow
                                  : i == 1 ? ConsoleColor.Gray
                                  : i == 2 ? ConsoleColor.DarkYellow
                                  : ConsoleColor.White;
                KirjutaRida(3 + i, rida, värv);
            }
            // Täidame tühjad kohad kui on vähem kui 5 tulemust
            for (int i = top.Count; i < TopArv; i++)
                KirjutaRida(3 + i, "║  -                              ║", ConsoleColor.DarkGray);
        }

        KirjutaRida(3 + TopArv, "╚" + new string('═', kastLaius - 2) + "╝", ConsoleColor.Yellow);

        Console.ResetColor();
    }
}
