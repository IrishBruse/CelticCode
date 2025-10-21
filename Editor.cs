namespace CelticCode;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using CelticCode.Api;

public class Editor : IEditorActions
{
    private List<string> lines;
    private string? filePath;
    private int cursorX;
    private int cursorY;
    private int topRow;
    private bool isRunning;
    private InputManager inputManager;
    private Thread? inputThread;
    private volatile bool shutdownRequested;
    public event Action<ConsoleKeyInfo>? OnInputReceived;
    private readonly IRenderer renderer;

    private const string EnableWordWrap = "\x1b[?7h";
    private const string DisableWordWrap = "\x1b[?7l";

    public Editor()
    {
        lines = [""];
        filePath = null;
        cursorX = 0;
        cursorY = 0;
        topRow = 0;
        isRunning = true;

        inputManager = new InputManager(this);
        inputThread = null;
        shutdownRequested = false;
        renderer = new ConsoleRenderer();

        File.WriteAllText("console.log", "");

        // Disable word wrap globally for the session
        Console.Write(DisableWordWrap);
        Console.Write("\x1b[?4l");
        Console.Write("\x1b[?1010l");
        Console.Write("\x1b[?1011l");
    }

    public void OpenFile(string filePath)
    {
        try
        {
            this.filePath = Path.GetFullPath(filePath);
            if (File.Exists(this.filePath))
            {
                lines = File.ReadAllLines(this.filePath).ToList();
                if (lines.Count == 0)
                {
                    lines.Add("");
                }
            }
        }
        catch (Exception e)
        {
            renderer.DrawText(e.ToString(), 0, 0);
        }
    }

    public void Run()
    {
        renderer.Clear();
        OnInputReceived += key =>
        {
            try
            {
                inputManager.ProcessInput(key);
                Render();
            }
            catch (Exception ex)
            {
                renderer.DrawText($"Input error: {ex.Message}", 0, 0);
            }
        };

        inputThread = new Thread(() =>
        {
            while (!shutdownRequested && isRunning)
            {
                try
                {
                    ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                    OnInputReceived?.Invoke(keyInfo);
                }
                catch (Exception)
                {
                    break;
                }
            }
        })
        {
            IsBackground = true,
            Name = "EditorInputThread"
        };

        inputThread.Start();

        LinuxConsoleResize.Resized += () =>
        {
            renderer.Clear();
            Render();
        };
        LinuxConsoleResize.StartWatching();

        while (isRunning)
        {
            Thread.Sleep(1000);
        }

        shutdownRequested = true;
        if (inputThread != null)
        {
            _ = inputThread.Join(500);
        }

        renderer.Clear();
        Console.Write(EnableWordWrap);
        renderer.DrawText("Editor closed.", 0, 0);
    }

    private void Render()
    {
        Console.CursorVisible = false;
        Console.SetCursorPosition(0, 0);

        Scroll();

        int a = topRow;
        int b = topRow + Console.WindowHeight;

        Log(Console.WindowHeight);

        renderer.DrawLines(lines[a..b].ToArray());
        Console.SetCursorPosition(cursorX, cursorY - topRow);
        Console.CursorVisible = true;
    }

    private void RenderStatusBar(StringBuilder buffer)
    {
        string position = $"Ln {cursorY + 1}, Col {cursorX + 1}";

        _ = buffer.Append("\u001b[7m");
        _ = buffer.Append(position);
        _ = buffer.Append(" \u001b[0m");
    }

    public void MoveCursor(int dx, int dy)
    {
        int newY = cursorY + dy;
        int newX = cursorX + dx;

        if (newY >= 0 && newY < lines.Count)
        {
            cursorY = newY;
        }

        string currentLine = lines[cursorY];
        if (newX >= 0 && newX <= currentLine.Length)
        {
            cursorX = newX;
        }
        else if (newX < 0 && cursorY > 0)
        {
            cursorY--;
            cursorX = lines[cursorY].Length;
        }
        else if (newX > currentLine.Length && cursorY < lines.Count - 1)
        {
            cursorY++;
            cursorX = 0;
        }

        if (cursorX > lines[cursorY].Length)
        {
            cursorX = lines[cursorY].Length;
        }

        Scroll();
    }

    public void Scroll()
    {
        if (cursorY < topRow)
        {
            topRow = cursorY;
        }
        if (cursorY >= topRow + Console.WindowHeight - 1)
        {
            topRow = cursorY - Console.WindowHeight + 2;
        }
    }

    public void InsertChar(char c)
    {
        if (cursorY < lines.Count)
        {
            lines[cursorY] = lines[cursorY].Insert(cursorX, c.ToString());
            cursorX++;
        }
    }

    public void InsertNewLine()
    {
        if (cursorY < lines.Count)
        {
            string currentLine = lines[cursorY];
            string textAfterCursor = currentLine[cursorX..];
            lines[cursorY] = currentLine[..cursorX];
            lines.Insert(cursorY + 1, textAfterCursor);
            cursorY++;
            cursorX = 0;
        }
    }

    public void HandleBackspace()
    {
        if (cursorX > 0)
        {
            lines[cursorY] = lines[cursorY].Remove(cursorX - 1, 1);
            cursorX--;
        }
        else if (cursorY > 0)
        {
            string currentLine = lines[cursorY];
            lines.RemoveAt(cursorY);
            cursorY--;
            cursorX = lines[cursorY].Length;
            lines[cursorY] += currentLine;
        }
    }

    public void HandleDelete()
    {
        if (cursorX < lines[cursorY].Length)
        {
            lines[cursorY] = lines[cursorY].Remove(cursorX, 1);
        }
        else if (cursorY < lines.Count - 1)
        {
            lines[cursorY] += lines[cursorY + 1];
            lines.RemoveAt(cursorY + 1);
        }
    }

    public void SaveFile()
    {
        if (filePath == null)
        {
            return;
        }

        try
        {
            File.WriteAllLines(filePath, lines);
        }
        catch (Exception e)
        {
            renderer.DrawText(e.ToString(), 0, 0);
        }
    }

    // Movement and State
    public void SetCursorX(int x) { cursorX = x; }
    public void SetCursorY(int y) { cursorY = y; }
    public int GetCurrentLineLength() { return lines[cursorY].Length; }
    public int GetLineCount() { return lines.Count; }

    // Editing
    public void Quit() { isRunning = false; }
}
