namespace CelticCode.Utility;

#pragma warning disable CA2211
#pragma warning disable IDE0022

public static class Ansi
{
    public static string AltBufferOn = "\x1b[?1049h";
    public static string AltBufferOff = "\x1b[?1049l";

    public static string Clear = "\x1b[2J";
    public static string ClearLineEnd = "\x1b[K";
    public static string ClearLineStart = "\x1b[1K";
    public static string ClearLineFull = "\x1b[2K";

    public static string Reset = "\x1b[0m";
    public static string Bold = "\x1b[1m";
    public static string Dim = "\x1b[2m";
    public static string Italic = "\x1b[3m";
    public static string Underline = "\x1b[4m";
    public static string Blink = "\x1b[5m";
    public static string Reverse = "\x1b[7m";
    public static string Hidden = "\x1b[8m";
    public static string Strike = "\x1b[9m";

    public static string ResetBold = "\x1b[22m";
    public static string ResetDim = "\x1b[22m";
    public static string ResetItalic = "\x1b[23m";
    public static string ResetUnderline = "\x1b[24m";
    public static string ResetBlink = "\x1b[25m";
    public static string ResetReverse = "\x1b[27m";
    public static string ResetHidden = "\x1b[28m";
    public static string ResetStrike = "\x1b[29m";

    public static string EnableMouse = "\x1b[?1000h\x1b[?1003h\x1b[?1006h";
    public static string DisableMouse = "\x1b[?1006l\x1b[?1003l\x1b[?1000l";

    public static string BracketedPasteOn = "\x1b[?2004h";
    public static string BracketedPasteOff = "\x1b[?2004l";

    public static string ColorFgBlack = "\x1b[30m";
    public static string ColorFgRed = "\x1b[31m";
    public static string ColorFgGreen = "\x1b[32m";
    public static string ColorFgYellow = "\x1b[33m";
    public static string ColorFgBlue = "\x1b[34m";
    public static string ColorFgMagenta = "\x1b[35m";
    public static string ColorFgCyan = "\x1b[36m";
    public static string ColorFgWhite = "\x1b[37m";
    public static string ColorFgDefault = "\x1b[39m";

    public static string ColorBgBlack = "\x1b[40m";
    public static string ColorBgRed = "\x1b[41m";
    public static string ColorBgGreen = "\x1b[42m";
    public static string ColorBgYellow = "\x1b[43m";
    public static string ColorBgBlue = "\x1b[44m";
    public static string ColorBgMagenta = "\x1b[45m";
    public static string ColorBgCyan = "\x1b[46m";
    public static string ColorBgWhite = "\x1b[47m";
    public static string ColorBgDefault = "\x1b[49m";

    public static string CursorHome() => "\x1b[H";
    public static string CursorTo(int x, int y) => $"\x1b[{y};{x}H";
    public static string CursorUp(int n = 1) => $"\x1b[{n}A";
    public static string CursorDown(int n = 1) => $"\x1b[{n}B";
    public static string CursorRight(int n = 1) => $"\x1b[{n}C";
    public static string CursorLeft(int n = 1) => $"\x1b[{n}D";
    public static string CursorNextLine(int n = 1) => $"\x1b[{n}E";
    public static string CursorPrevLine(int n = 1) => $"\x1b[{n}F";
    public static string CursorCol(int col) => $"\x1b[{col}G";

    public static string HideCursor = "\x1b[?25l";
    public static string ShowCursor = "\x1b[?25h";

    public static string SaveCursorPos = "\x1b[s";
    public static string RestoreCursorPos = "\x1b[u";

    public static string DisableWrap = "\x1b[?7l";
    public static string EnableWrap = "\x1b[?7h";

    public static string ScrollUp(int n = 1) => $"\x1b[{n}S";
    public static string ScrollDown(int n = 1) => $"\x1b[{n}T";

    public static string ColorFg256(int id) => $"\x1b[38;5;{id}m";
    public static string ColorBg256(int id) => $"\x1b[48;5;{id}m";

    public static string ColorFgRgb(byte r, byte g, byte b) => $"\x1b[38;2;{r};{g};{b}m";
    public static string ColorBgRgb(byte r, byte g, byte b) => $"\x1b[48;2;{r};{g};{b}m";
}
