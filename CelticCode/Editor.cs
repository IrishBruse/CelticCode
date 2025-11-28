namespace CelticCode;

using System;
using System.IO;
using System.Text;
using CelticCode.Utility;

public class Editor : IDisposable
{
    private bool Running { get; set; }
    private PieceTable buffer = new("");
    private string file = string.Empty;

    private int width;
    private int height;
    private Point cursor;
    private InputReader? inputReader;

    public void OpenFile(string file)
    {
        this.file = file;
        string content = File.Exists(file) ? File.ReadAllText(file) : "";
        buffer = new(content);
    }

    public void OpenUntitled()
    {
        buffer = new PieceTable("");
    }

    public void Start()
    {
        // ... (Your existing Init logic is fine) ...
        LinuxConsoleResize.Resized += Resized;
        LinuxConsoleResize.StartWatching();

        inputReader = new InputReader();
        inputReader.Start();

        Terminal.TreatControlCAsInput();
        Terminal.AltBufferOn();
        Terminal.Clear();
        Terminal.CursorTo(0, 0);
        Terminal.Write(Ansi.DisableWrap);

        Running = true;
        while (Running)
        {
            Run();
        }

        inputReader.Stop();
        Terminal.AltBufferOff();
        Terminal.WriteLine("Exited.");
    }

    private void Run()
    {
        Terminal.CursorHide();
        Render();
        Terminal.CursorShow();

        int currentLineLen = GetLineLength(cursor.Y);
        if (cursor.X > currentLineLen) cursor.X = currentLineLen;

        Terminal.Write(Ansi.CursorTo(cursor.X + 1, cursor.Y + 1));

        HandleInput();
    }

    private static StringBuilder RenderBuffer = new();

    private void Render()
    {
        _ = RenderBuffer.Clear();
        _ = RenderBuffer.Append(Ansi.CursorTo(0, 0));

        for (int i = 0; i < height; i++)
        {
            _ = RenderBuffer.Append(Ansi.ClearLineFull);

            string lineContent = buffer.GetTextInRange(i, i);

            lineContent = lineContent.Replace("\n", "").Replace("\r", "");

            _ = RenderBuffer.Append(lineContent);

            if (i != height - 1)
            {
                _ = RenderBuffer.Append('\n');
            }
        }

        Terminal.Write(RenderBuffer.ToString());
    }

    private void Resized()
    {
        width = Console.WindowWidth;
        height = Console.WindowHeight;
        inputReader?.Interrupt();
    }

    private void HandleInput()
    {
        InputEvent inputEvent = inputReader!.GetNextInput();
        switch (inputEvent.Type)
        {
            case EventType.Interrupt: return;
            case EventType.Keyboard: ProcessKeyboardInput(inputEvent.Key); return;
            case EventType.MouseDown: ProcessMouseInput(inputEvent.Pos); return;
            case EventType.MouseUp: return;
        }
    }

    private void ProcessKeyboardInput(ConsoleKeyInfo key)
    {
        if (key.Modifiers == ConsoleModifiers.Control && (key.Key == ConsoleKey.Q || key.Key == ConsoleKey.C))
        {
            Running = false;
            return;
        }

        if (key.Modifiers == ConsoleModifiers.Control && key.Key == ConsoleKey.S)
        {
            File.WriteAllText($"{file}.tmp", buffer.GetAllText());
            return;
        }

        int lineLen = GetLineLength(cursor.Y);
        int totalLines = buffer.LineCount;

        switch (key.Key)
        {
            case ConsoleKey.UpArrow:
                if (cursor.Y > 0) cursor.Y--;
                break;
            case ConsoleKey.DownArrow:
                if (cursor.Y < totalLines) cursor.Y++;
                break;
            case ConsoleKey.LeftArrow:
                if (cursor.X > 0)
                {
                    cursor.X--;
                }
                else if (cursor.Y > 0)
                {
                    cursor.Y--;
                    cursor.X = GetLineLength(cursor.Y);
                }
                break;
            case ConsoleKey.RightArrow:
                if (cursor.X < lineLen)
                {
                    cursor.X++;
                }
                else if (cursor.Y < totalLines)
                {
                    cursor.X = 0;
                    cursor.Y++;
                }
                break;
            case ConsoleKey.Home:
                cursor.X = 0;
                break;
            case ConsoleKey.End:
                cursor.X = lineLen;
                break;

            case ConsoleKey.Enter:
                int enterOffset = GetLinearOffset(cursor.X, cursor.Y);
                buffer.Insert(enterOffset, "\n");
                cursor.Y++;
                cursor.X = 0;
                break;

            case ConsoleKey.Backspace:
                int bsOffset = GetLinearOffset(cursor.X, cursor.Y);
                if (bsOffset > 0)
                {
                    if (cursor.X > 0)
                    {
                        cursor.X--;
                    }
                    else if (cursor.Y > 0)
                    {
                        cursor.Y--;
                        cursor.X = GetLineLength(cursor.Y);
                    }

                    buffer.Delete(bsOffset - 1, 1);
                }
                break;

            case ConsoleKey.Delete:
                int delOffset = GetLinearOffset(cursor.X, cursor.Y);
                if (delOffset < buffer.Length)
                {
                    buffer.Delete(delOffset, 1);
                }
                break;

            default:
                if (!char.IsControl(key.KeyChar))
                {
                    // If the cursor is on the virtual line past the last newline,
                    // insert a newline first so typing creates a new physical line.
                    // Use `>` here: when `cursor.Y == buffer.LineCount` that refers
                    // to the existing last line (which can be empty if the file
                    // ends with a trailing newline). Only insert when the cursor
                    // is strictly beyond the last existing line.
                    if (cursor.Y > buffer.LineCount)
                    {
                        int newlineOffset = buffer.GetOffsetAtLine(cursor.Y);
                        buffer.Insert(newlineOffset, "\n");
                        cursor.Y++;
                        cursor.X = 0;
                    }

                    int insOffset = GetLinearOffset(cursor.X, cursor.Y);
                    buffer.Insert(insOffset, key.KeyChar.ToString());
                    cursor.X++;
                }
                break;
        }
    }

    private void ProcessMouseInput(Point pos)
    {
        cursor.Y = pos.Y;
        int w = GetLineLength(pos.Y);
        cursor.X = w;
    }

    private int GetLinearOffset(int x, int y)
    {
        int lineStart = buffer.GetOffsetAtLine(y);

        int lineLen = GetLineLength(y);
        int safeX = Math.Min(x, lineLen);

        return lineStart + safeX;
    }

    private int GetLineLength(int y)
    {
        string line = buffer.GetTextInRange(y, y);
        return line.TrimEnd('\r', '\n').Length;
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        inputReader?.Dispose();
    }
}
