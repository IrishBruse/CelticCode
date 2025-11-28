namespace CelticCode;

public class Program
{
    public static void Main(string[] args)
    {
        Editor editor = new();

        if (args.Length > 0)
        {
            editor.OpenFile(args[0]);
        }

        editor.Start();
    }
}
