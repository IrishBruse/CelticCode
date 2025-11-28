namespace CelticCode.Utility;

using System;

#pragma warning disable CA2211
#pragma warning disable IDE0022

public static class Terminal
{
    public static void AltBufferOn() => Write(Ansi.AltBufferOn);
    public static void AltBufferOff() => Write(Ansi.AltBufferOff);

    public static void Clear() => Write(Ansi.Clear);
    public static void ClearLineEnd() => Write(Ansi.ClearLineEnd);
    public static void ClearLineFull() => Write(Ansi.ClearLineFull);
    public static void ClearLineStart() => Write(Ansi.ClearLineStart);

    public static void CursorHome() => Write(Ansi.CursorHome());
    public static void CursorTo(int row, int col) => Write(Ansi.CursorTo(row, col));
    public static void CursorUp(int n = 1) => Write(Ansi.CursorUp(n));
    public static void CursorDown(int n = 1) => Write(Ansi.CursorDown(n));
    public static void CursorRight(int n = 1) => Write(Ansi.CursorRight(n));
    public static void CursorLeft(int n = 1) => Write(Ansi.CursorLeft(n));
    public static void CursorNextLine(int n = 1) => Write(Ansi.CursorNextLine(n));
    public static void CursorPrevLine(int n = 1) => Write(Ansi.CursorPrevLine(n));
    public static void CursorCol(int col) => Write(Ansi.CursorCol(col));

    public static void CursorShow() => Write(Ansi.ShowCursor);
    public static void CursorHide() => Write(Ansi.HideCursor);
    public static void SaveCursorPos() => Write(Ansi.SaveCursorPos);
    public static void RestoreCursorPos() => Write(Ansi.RestoreCursorPos);

    public static void TreatControlCAsInput() => Console.TreatControlCAsInput = true;

    public static void Write(string message)
    {
        Console.Out.Write(message);
    }

    public static void WriteLine(string message)
    {
        Console.Out.WriteLine(message);
    }
}
