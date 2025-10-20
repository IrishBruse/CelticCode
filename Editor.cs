namespace CelticCode;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

/// <summary>
/// A simple terminal-based text editor written in C#.
/// </summary>
public class Editor
{
    // --- Editor State ---
    private List<string> _lines;
    private string _filePath;
    private int _cursorX;
    private int _cursorY;
    private int _topRow; // The first row of the file being displayed on screen
    private bool _isRunning;
    private string _statusMessage;
    private DateTime _statusMessageTimestamp;

    /// <summary>
    /// Initializes a new instance of the Editor.
    /// </summary>
    public Editor()
    {
        _lines = new List<string> { "" };
        _filePath = null;
        _cursorX = 0;
        _cursorY = 0;
        _topRow = 0;
        _isRunning = true;
        _statusMessage = "Ctrl+S to Save | Ctrl+Q to Quit";
    }

    /// <summary>
    /// Opens a file and loads its content into the editor buffer.
    /// </summary>
    /// <param name="filePath">The path to the file to open.</param>
    public void OpenFile(string filePath)
    {
        try
        {
            _filePath = Path.GetFullPath(filePath);
            if (File.Exists(_filePath))
            {
                _lines = File.ReadAllLines(_filePath).ToList();
                // Ensure there's at least one empty line if the file is empty
                if (_lines.Count == 0)
                {
                    _lines.Add("");
                }
            }
            else
            {
                SetStatusMessage($"New file: {_filePath}");
            }
        }
        catch (Exception e)
        {
            SetStatusMessage($"Error opening file: {e.Message}");
            // Let it run as an untitled new file
        }
    }

    /// <summary>
    /// The main loop of the editor.
    /// </summary>
    public void Run()
    {
        Console.Clear();
        while (_isRunning)
        {
            Render();
            ProcessInput();
        }
        Console.Clear();
        Console.WriteLine("Editor closed.");
    }

    /// <summary>
    /// Processes user input from the keyboard.
    /// </summary>
    private void ProcessInput()
    {
        var keyInfo = Console.ReadKey(true);
        switch (keyInfo.Key)
        {
            // --- Control Keys ---
            case ConsoleKey.Q when keyInfo.Modifiers == ConsoleModifiers.Control:
                _isRunning = false;
                break;
            case ConsoleKey.S when keyInfo.Modifiers == ConsoleModifiers.Control:
                SaveFile();
                break;

            // --- Cursor Movement ---
            case ConsoleKey.UpArrow:
                MoveCursor(0, -1);
                break;
            case ConsoleKey.DownArrow:
                MoveCursor(0, 1);
                break;
            case ConsoleKey.LeftArrow:
                MoveCursor(-1, 0);
                break;
            case ConsoleKey.RightArrow:
                MoveCursor(1, 0);
                break;
            case ConsoleKey.Home:
                _cursorX = 0;
                break;
            case ConsoleKey.End:
                if (_cursorY < _lines.Count)
                    _cursorX = _lines[_cursorY].Length;
                break;
            case ConsoleKey.PageUp:
                _cursorY = _topRow;
                for (int i = 0; i < Console.WindowHeight - 2; i++) MoveCursor(0, -1);
                break;
            case ConsoleKey.PageDown:
                _cursorY = _topRow + Console.WindowHeight - 2;
                if (_cursorY >= _lines.Count) _cursorY = _lines.Count - 1;
                for (int i = 0; i < Console.WindowHeight - 2; i++) MoveCursor(0, 1);
                break;

            // --- Text Editing ---
            case ConsoleKey.Enter:
                InsertNewLine();
                break;
            case ConsoleKey.Backspace:
                HandleBackspace();
                break;
            case ConsoleKey.Delete:
                HandleDelete();
                break;
            case ConsoleKey.Tab:
                for (int i = 0; i < 4; i++) InsertChar(' ');
                break;

            // --- Default Character Input ---
            default:
                if (!char.IsControl(keyInfo.KeyChar))
                {
                    InsertChar(keyInfo.KeyChar);
                }
                break;
        }
    }

    /// <summary>
    /// Renders the entire editor screen, including text buffer and status bar.
    /// </summary>
    private void Render()
    {
        Console.CursorVisible = false;
        Console.SetCursorPosition(0, 0);

        Scroll();

        var buffer = new System.Text.StringBuilder();

        for (int y = 0; y < Console.WindowHeight - 1; y++)
        {
            int fileRow = _topRow + y;
            if (fileRow < _lines.Count)
            {
                buffer.Append(_lines[fileRow].PadRight(Console.WindowWidth));
            }
            else
            {
                // Draw tilde for lines not part of the file
                buffer.Append('~');
                buffer.Append(' ', Console.WindowWidth - 1);
            }
        }

        RenderStatusBar(buffer);

        Console.Write(buffer.ToString());
        Console.SetCursorPosition(_cursorX, _cursorY - _topRow);
        Console.CursorVisible = true;
    }

    /// <summary>
    /// Renders the status bar at the bottom of the screen.
    /// </summary>
    private void RenderStatusBar(System.Text.StringBuilder buffer)
    {
        if ((DateTime.Now - _statusMessageTimestamp).TotalSeconds > 5)
        {
            _statusMessage = "Ctrl+S to Save | Ctrl+Q to Quit";
        }

        string fileName = _filePath == null ? "[No Name]" : Path.GetFileName(_filePath);
        string position = $"Ln {_cursorY + 1}, Col {_cursorX + 1}";

        string status = _statusMessage.PadRight(Console.WindowWidth - fileName.Length - position.Length - 2);

        buffer.Append("\u001b[7m"); // Invert colors
        buffer.Append(fileName);
        buffer.Append(status);
        buffer.Append(position);
        buffer.Append(" \u001b[0m"); // Reset colors
    }

    /// <summary>
    /// Moves the cursor, handling wrapping and boundaries.
    /// </summary>
    private void MoveCursor(int dx, int dy)
    {
        int newY = _cursorY + dy;
        int newX = _cursorX + dx;

        // Vertical movement
        if (newY >= 0 && newY < _lines.Count)
        {
            _cursorY = newY;
        }

        // Horizontal movement
        string currentLine = _lines[_cursorY];
        if (newX >= 0 && newX <= currentLine.Length)
        {
            _cursorX = newX;
        }
        else if (newX < 0 && _cursorY > 0) // Wrap to previous line
        {
            _cursorY--;
            _cursorX = _lines[_cursorY].Length;
        }
        else if (newX > currentLine.Length && _cursorY < _lines.Count - 1) // Wrap to next line
        {
            _cursorY++;
            _cursorX = 0;
        }

        // Ensure cursor doesn't go past the end of the current line after vertical move
        if (_cursorX > _lines[_cursorY].Length)
        {
            _cursorX = _lines[_cursorY].Length;
        }
    }

    /// <summary>
    /// Adjusts the viewport (_topRow) if the cursor moves off-screen.
    /// </summary>
    private void Scroll()
    {
        if (_cursorY < _topRow)
        {
            _topRow = _cursorY;
        }
        if (_cursorY >= _topRow + Console.WindowHeight - 1)
        {
            _topRow = _cursorY - Console.WindowHeight + 2;
        }
    }

    /// <summary>
    /// Inserts a character at the cursor position.
    /// </summary>
    private void InsertChar(char c)
    {
        if (_cursorY < _lines.Count)
        {
            _lines[_cursorY] = _lines[_cursorY].Insert(_cursorX, c.ToString());
            _cursorX++;
        }
    }

    /// <summary>
    /// Inserts a new line at the cursor position.
    /// </summary>
    private void InsertNewLine()
    {
        if (_cursorY < _lines.Count)
        {
            string currentLine = _lines[_cursorY];
            string textAfterCursor = currentLine.Substring(_cursorX);
            _lines[_cursorY] = currentLine.Substring(0, _cursorX);
            _lines.Insert(_cursorY + 1, textAfterCursor);
            _cursorY++;
            _cursorX = 0;
        }
    }

    /// <summary>
    /// Handles the Backspace key press.
    /// </summary>
    private void HandleBackspace()
    {
        if (_cursorX > 0)
        {
            _lines[_cursorY] = _lines[_cursorY].Remove(_cursorX - 1, 1);
            _cursorX--;
        }
        else if (_cursorY > 0) // At the start of a line
        {
            string currentLine = _lines[_cursorY];
            _lines.RemoveAt(_cursorY);
            _cursorY--;
            _cursorX = _lines[_cursorY].Length;
            _lines[_cursorY] += currentLine;
        }
    }

    /// <summary>
    /// Handles the Delete key press.
    /// </summary>
    private void HandleDelete()
    {
        if (_cursorX < _lines[_cursorY].Length)
        {
            _lines[_cursorY] = _lines[_cursorY].Remove(_cursorX, 1);
        }
        else if (_cursorY < _lines.Count - 1) // At the end of a line
        {
            _lines[_cursorY] += _lines[_cursorY + 1];
            _lines.RemoveAt(_cursorY + 1);
        }
    }

    /// <summary>
    /// Saves the current buffer to the file.
    /// </summary>
    private void SaveFile()
    {
        if (_filePath == null)
        {
            // In a real editor, you'd prompt for a filename here.
            // For simplicity, we'll just report an error.
            SetStatusMessage("Cannot save, no file path specified.");
            return;
        }

        try
        {
            File.WriteAllLines(_filePath, _lines);
            SetStatusMessage($"Saved {_lines.Count} lines to {_filePath}");
        }
        catch (Exception e)
        {
            SetStatusMessage($"Error saving file: {e.Message}");
        }
    }

    /// <summary>
    /// Sets a temporary status message to be displayed in the status bar.
    /// </summary>
    private void SetStatusMessage(string message)
    {
        _statusMessage = message;
        _statusMessageTimestamp = DateTime.Now;
    }
}
