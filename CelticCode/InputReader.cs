namespace CelticCode;

using System;
using System.Collections.Concurrent;
using System.Text;
using System.Threading;
using CelticCode.Utility;

public class InputReader : IDisposable
{
    private BlockingCollection<InputEvent>? inputQueue;
    private Thread? inputThread;

    public void Start()
    {
        inputQueue = new BlockingCollection<InputEvent>();
        inputThread = new Thread(() =>
        {
            try
            {
                while (true)
                {
                    ConsoleKeyInfo k = Console.ReadKey(true);
                    if (k.KeyChar == '\x1b')
                    {
                        InputEvent? mouseEvent = ParseMouseSequence();
                        if (mouseEvent.HasValue)
                        {
                            inputQueue.Add(mouseEvent.Value);
                        }
                    }
                    else
                    {
                        inputQueue.Add(InputEvent.FromKey(k));
                    }
                }
            }
            catch (InvalidOperationException)
            {
                // collection completed -> exit thread
            }
            catch (ThreadAbortException)
            {
                // ignore
            }
        })
        {
            IsBackground = true
        };
        inputThread.Start();
    }

    private static InputEvent? ParseMouseSequence()
    {
        StringBuilder sb = new();

        while (Console.KeyAvailable)
        {
            _ = sb.Append(Console.ReadKey(true).KeyChar);
        }

        string seq = sb.ToString();

        // [<35;50;3M
        if (seq.StartsWith("[<", StringComparison.Ordinal))
        {
            // 35;50;3M
            string[] parts = seq[2..].Split(';', 'm', 'M');
            if (parts.Length < 3)
            {
                return null;
            }

            if (int.TryParse(parts[0], out int type))
            {
                switch (type)
                {
                    case 35: // move
                        break;

                    case 0: // click
                        if (int.TryParse(parts[1], out int x) && int.TryParse(parts[2], out int y))
                        {
                            Point pos = new(x - 1, y - 1);

                            if (seq.EndsWith('M'))
                            {
                                return new InputEvent(EventType.MouseDown) { Pos = pos };
                            }
                            else
                            {
                                return new InputEvent(EventType.MouseUp) { Pos = pos };
                            }
                        }
                        break;

                    default: // Unknown
                        break;
                }
            }
        }

        return null;
    }

    public InputEvent GetNextInput()
    {
        try
        {
            return inputQueue!.Take();
        }
        catch (InvalidOperationException)
        {
            // collection completed
            return InputEvent.Interrupt();
        }
    }

    public void Interrupt()
    {
        if (inputQueue != null && !inputQueue.IsAddingCompleted)
        {
            try
            {
                inputQueue.Add(InputEvent.Interrupt());
            }
            catch
            {
                // ignore if already completed
            }
        }
    }

    public void Stop()
    {
        inputQueue?.CompleteAdding();
        if (inputThread != null && !inputThread.Join(50))
        {
            // thread didn't exit cleanly, will clean up when backgrounded
        }
    }

    public void Dispose()
    {
        Stop();
        inputQueue?.Dispose();
        GC.SuppressFinalize(this);
    }
}

public enum EventType
{
    Interrupt,
    Keyboard,
    MouseMove,
    MouseDown,
    MouseUp,
}

public struct InputEvent(EventType type)
{
    public EventType Type { get; } = type;
    public ConsoleKeyInfo Key { get; set; }
    public Point Pos { get; set; }

    public static InputEvent Interrupt()
    {
        return new(EventType.Interrupt);
    }

    public static InputEvent FromKey(ConsoleKeyInfo k)
    {
        return new(EventType.Keyboard) { Key = k };
    }

}
