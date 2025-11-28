namespace CelticCode;

using System;
using CelticCode.Api;

public class ConsoleRenderer : IRenderer
{
    public void DrawText(string text, int x, int y)
    {
        Console.SetCursorPosition(x, y);
        Console.Write(text);
    }

    public void DrawLines(string[] lines)
    {
        Console.SetCursorPosition(0, 0);

        int l = 0;
        foreach (string line in lines)
        {
            Console.Write(line.PadRight(Console.WindowWidth));
            Console.SetCursorPosition(0, l);

            l++;
        }
    }

    public void Clear()
    {
        Console.Clear();
    }
}
