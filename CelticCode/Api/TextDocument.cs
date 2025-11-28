namespace CelticCode.Api;

using System.Collections.Generic;
using System.IO;

public class TextDocument
{
    private List<string> lines = [];
    public string? Path { get; set; }

    public TextDocument() { }
    public TextDocument(string? path)
    {
        Path = path;
    }


    public void Save()
    {
        if (Path != null)
        {
            File.WriteAllLines(Path, lines);
        }
    }

    public void Load()
    {
        if (Path != null)
        {
            lines = new(File.ReadAllLines(Path));
        }
    }
}
