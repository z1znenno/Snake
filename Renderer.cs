namespace SnakeGame;

public static class Renderer
{
    public const int RakuLaius = 2;
    public const int YNihe = 2;

    public static void JoonistaRakk(int rakuX, int rakuY, ConsoleColor värv, string sümbol = "  ")
    {
        Console.SetCursorPosition(rakuX * RakuLaius + 1, rakuY + YNihe);
        Console.BackgroundColor = värv;
        Console.ForegroundColor = ConsoleColor.Black;
        Console.Write(sümbol);
        Console.ResetColor();
    }

    public static void KustutaRakk(int rakuX, int rakuY)
    {
        Console.SetCursorPosition(rakuX * RakuLaius + 1, rakuY + YNihe);
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.Write("  ");
        Console.ResetColor();
    }

    public static void JoonistaVäli(int laius, int kõrgus)
    {
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        for (int y = 0; y < kõrgus; y++)
        {
            Console.SetCursorPosition(1, y + YNihe);
            Console.Write(new string(' ', laius * RakuLaius));
        }
        Console.ResetColor();
    }

    public static void JoonistaRaam(int laius, int kõrgus)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;

        Console.SetCursorPosition(0, YNihe - 1);
        Console.Write("╔" + new string('═', laius * RakuLaius) + "╗");

        for (int y = 0; y < kõrgus; y++)
        {
            Console.SetCursorPosition(0, y + YNihe);
            Console.Write("║");
            Console.SetCursorPosition(laius * RakuLaius + 1, y + YNihe);
            Console.Write("║");
        }

        Console.SetCursorPosition(0, kõrgus + YNihe);
        Console.Write("╚" + new string('═', laius * RakuLaius) + "╝");

        Console.ResetColor();
    }

    // Skoor ja kiirus kuvatakse ülaosas
    // kiirustase: 1 = aeglane ... 5 = väga kiire
    public static void UuendaSkoor(int laius, int skoor, int kiirustase)
    {
        // Tärnid näitavad kiirust visuaalselt: ★★★☆☆
        string tärnid = new string('★', kiirustase) + new string('☆', 5 - kiirustase);

        Console.SetCursorPosition(0, 0);
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" 🐍 SNAKE  ");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("⭐ Skoor: ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write($"{skoor,-6}");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("Kiirus: ");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write($"{tärnid}  ");
        Console.ResetColor();
    }

    public static void KuvaPaus(int laius, int kõrgus)
    {
        string[] read = {
            "  ╔══════════════════╗  ",
            "  ║      PAUS        ║  ",
            "  ║  [P] Jätka       ║  ",
            "  ╚══════════════════╝  "
        };

        int startY = kõrgus / 2 - 2;
        foreach (var rida in read)
        {
            int startX = (laius * RakuLaius - rida.Length) / 2 + 1;
            Console.SetCursorPosition(startX, startY + YNihe);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.BackgroundColor = ConsoleColor.DarkGreen;
            Console.Write(rida);
            startY++;
        }
        Console.ResetColor();
    }

    public static void KustutaPaus(int laius, int kõrgus)
    {
        // Kustutame pausi kasti (kirjutame tühikud peale)
        int startY = kõrgus / 2 - 2;
        for (int i = 0; i < 4; i++)
        {
            Console.SetCursorPosition(1, startY + YNihe + i);
            Console.BackgroundColor = ConsoleColor.DarkGreen;
            Console.Write(new string(' ', laius * RakuLaius));
        }
        Console.ResetColor();
    }

    public static void KuvaGameOver(int laius, int kõrgus, int skoor, KaotusePõhjus põhjus)
    {
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        for (int y = 0; y < kõrgus; y++)
        {
            Console.SetCursorPosition(1, y + YNihe);
            Console.Write(new string(' ', laius * RakuLaius));
        }

        // Põhjusest sõltuv sõnum
        string põhjusTekst = põhjus == KaotusePõhjus.Enese
            ? "║ Hammustasid ennast! ║"
            : "║  Põrkasid seinasse! ║";

        string[] read = {
            "  ╔════════════════════╗  ",
            "  ║    MÄNG LÄBI!     ║  ",
            $"  {põhjusTekst}  ",
            $"  ║    Skoor: {skoor,-9}║  ",
            "  ║    Sisesta nimi     ║  ",
            "  ╚════════════════════╝  "
        };

        int startY = kõrgus / 2 - 3;
        foreach (var rida in read)
        {
            int startX = (laius * RakuLaius - rida.Length) / 2 + 1;
            Console.SetCursorPosition(startX, startY + YNihe);
            Console.ForegroundColor = põhjus == KaotusePõhjus.Enese
                ? ConsoleColor.Red
                : ConsoleColor.Yellow;
            Console.BackgroundColor = ConsoleColor.DarkGreen;
            Console.Write(rida);
            startY++;
        }
        Console.ResetColor();
    }
}
