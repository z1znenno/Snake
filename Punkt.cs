public class Punkt
{
    public int X { get; set; }
    public int Y { get; set; }

    public Punkt(int x, int y)
    {
        X = x;
        Y = y;
    }

    public bool VõrdubAsukoht(Punkt teine) => X == teine.X && Y == teine.Y;
}
