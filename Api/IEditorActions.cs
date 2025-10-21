namespace CelticCode.Api;

public interface IEditorActions
{
    // Movement and State
    void MoveCursor(int dx, int dy);
    void SetCursorX(int x);
    void SetCursorY(int y);
    int GetCurrentLineLength();
    int GetLineCount();

    // Editing
    void InsertChar(char c);
    void InsertNewLine();
    void HandleBackspace();
    void HandleDelete();

    // File/Program
    void SaveFile();
    void Quit();
}
