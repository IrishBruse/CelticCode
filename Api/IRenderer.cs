namespace CelticCode.Api;

public interface IRenderer
{
    void DrawText(string text, int x, int y);
    void DrawLines(string[] lines);
    void Clear();
}
