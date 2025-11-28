namespace CelticCode;

using System;
using CelticCode.Api;

public class InputManager(IEditorActions actions)
{
    private readonly IEditorActions editorActions = actions;

    public void ProcessInput()
    {
        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
        ProcessInput(keyInfo);
    }

    public void ProcessInput(ConsoleKeyInfo keyInfo)
    {
        IEditorActions actions = editorActions;

        switch (keyInfo.Key)
        {
            case ConsoleKey.C when keyInfo.Modifiers == ConsoleModifiers.Control:
            case ConsoleKey.Q when keyInfo.Modifiers == ConsoleModifiers.Control:
                actions.Quit();
                break;
            case ConsoleKey.S when keyInfo.Modifiers == ConsoleModifiers.Control:
                actions.SaveFile();
                break;

            case ConsoleKey.UpArrow:
                actions.MoveCursor(0, -1);
                break;
            case ConsoleKey.DownArrow:
                actions.MoveCursor(0, 1);
                break;
            case ConsoleKey.LeftArrow:
                actions.MoveCursor(-1, 0);
                break;
            case ConsoleKey.RightArrow:
                actions.MoveCursor(1, 0);
                break;
            case ConsoleKey.Home:
                actions.SetCursorX(0);
                break;
            case ConsoleKey.End:
                actions.SetCursorX(actions.GetCurrentLineLength());
                break;
            case ConsoleKey.PageUp:
                actions.SetCursorY(0);
                break;
            case ConsoleKey.PageDown:
                actions.SetCursorY(actions.GetLineCount() - 1);
                break;

            case ConsoleKey.Enter:
                actions.InsertNewLine();
                break;
            case ConsoleKey.Backspace:
                actions.HandleBackspace();
                break;
            case ConsoleKey.Delete:
                actions.HandleDelete();
                break;
            case ConsoleKey.Tab:
                for (int i = 0; i < 4; i++) actions.InsertChar(' ');
                break;

            default:
                if (!char.IsControl(keyInfo.KeyChar))
                {
                    actions.InsertChar(keyInfo.KeyChar);
                }
                break;
        }
    }
}
