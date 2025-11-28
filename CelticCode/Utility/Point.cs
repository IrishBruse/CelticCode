namespace CelticCode.Utility;

#pragma warning disable CA1051

public struct Point(int x, int y)
{
    public int X = x;
    public int Y = y;

    public static Point operator +(Point a, Point b)
    {
        return new(a.X + b.X, a.Y + b.Y);
    }

    public override readonly string ToString()
    {
        return $"{X},{Y}";
    }
}
