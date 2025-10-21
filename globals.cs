#pragma warning disable CS8019
global using static Globals;
#pragma warning restore CS8019

#pragma warning disable CA1050

public static class Globals
{
    private static readonly string LogFilePath = "console.log";

    public static void Log<T>(T text)
    {
        if (text == null) return;

        try
        {
            File.AppendAllText(LogFilePath, text.ToString() + Environment.NewLine);
        }
        catch
        {
            // Optionally handle errors (e.g., permissions)
        }
    }
}
