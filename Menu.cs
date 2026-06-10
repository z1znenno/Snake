namespace SnakeGame;

public class Menu
{
    private const int Laius = 30;
    private const int Kõrgus = 20;

    private readonly string[] valikud = {
        "  🎮  Mängi (Lihtne)   ",
        "  ⚡  Mängi (Keskmine) ",
        "  🔥  Mängi (Raske)   ",
        "  🏆  Edetabel         ",
        "  ❌  Välju            "
    };

    private int valitudRida = 0;

    public (bool mängi, int kiirus) Näita()
    {
        while (true)
        {
            JoonistaMenu();

            ConsoleKey klahv = Console.ReadKey(true).Key;

            switch (klahv)
            {
                case ConsoleKey.UpArrow:
                    valitudRida = (valitudRida - 1 + valikud.Length) % valikud.Length;
                    break;

                case ConsoleKey.DownArrow:
                    valitudRida = (valitudRida + 1) % valikud.Length;
                    break;

                case ConsoleKey.Enter:
                    switch (valitudRida)
                    {
                        case 0: return (true, 180); // Lihtne
                        case 1: return (true, 120); // Keskmine
                        case 2: return (true, 70);  // Raske
                        case 3:
                            NäitaEdetabel();
                            break;
                        case 4:
                            return (false, 0);      // Välju
                    }
                    break;

                case ConsoleKey.Escape:
                    return (false, 0);
            }
        }
    }

    private void JoonistaMenu()
    {
        Console.Clear();

        int kokku = Laius * Renderer.RakuLaius + 2;
        int kastLaius = 32;
        int startX = (kokku - kastLaius) / 2;

        // Logo
        string[] logo = {
            @"  ___  _  _   _   _  _____ ",
            @" / __|| \| | / \ | |/ / __|",
            @" \__ \| .` || o || ' <| _| ",
            @" |___/|_|\_||_n_||_|\_\___|",
        };

        int logoY = 2;
        foreach (var rida in logo)
        {
            Console.SetCursorPosition((kokku - rida.Length) / 2, logoY++);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(rida);
        }

        // Alapealkiri
        Console.SetCursorPosition((kokku - 22) / 2, logoY + 1);
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.Write("── Kasuta ↑↓ ja Enter ──");

        // Menüü valikud
        int menuY = logoY + 3;
        for (int i = 0; i < valikud.Length; i++)
        {
            string rida = valikud[i].PadRight(kastLaius - 4);
            Console.SetCursorPosition(startX, menuY + i * 2);

            if (i == valitudRida)
            {
                // Valitud rida – roheline taust
                Console.BackgroundColor = ConsoleColor.DarkGreen;
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"▶ {rida} ◀");
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.Black;
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write($"  {rida}   ");
            }

            Console.ResetColor();
        }

        // Alumine viide
        int allY = menuY + valikud.Length * 2 + 1;
        Console.SetCursorPosition((kokku - 28) / 2, allY);
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("Esc – välju igal ajal mängust");
        Console.ResetColor();
    }

    private void NäitaEdetabel()
    {
        Console.Clear();
        // Joonistame rohelise välja tausta
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        for (int y = 0; y < Kõrgus + Renderer.YNihe; y++)
        {
            Console.SetCursorPosition(0, y);
            Console.Write(new string(' ', Laius * Renderer.RakuLaius + 2));
        }
        Console.ResetColor();

        Edetabel.KuvaEdetabel(Laius, Kõrgus);

        // Tagasi viide
        Console.SetCursorPosition(0, Kõrgus + Renderer.YNihe + 1);
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write(" [Enter / Esc]  Tagasi menüüsse");
        Console.ResetColor();

        ConsoleKey k;
        do { k = Console.ReadKey(true).Key; }
        while (k != ConsoleKey.Enter && k != ConsoleKey.Escape);
    }
}