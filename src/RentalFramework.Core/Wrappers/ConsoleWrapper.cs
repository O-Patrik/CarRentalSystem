using RentalFramework.Core.Abstractions;

namespace RentalFramework.Core.Wrappers;

public sealed class ConsoleWrapper : IConsoleService
{
    public void Write(string message)
    {
        Console.Write(message);
    }

    public void WriteLine(string message)
    {
        Console.WriteLine(message);
    }

    public string? ReadLine()
    {
        return Console.ReadLine();
    }

    public string ReadSecret()
    {
        if (Console.IsInputRedirected)
            throw new InvalidOperationException(
                "Interactive console required.");

        var password = new System.Text.StringBuilder();

        while (true)
        {
            var key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password.ToString();
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password.Length--;
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
                Console.Write("*");
            }
        }
    }

    public void Clear()
    {
        if (!Console.IsOutputRedirected)
            Console.Clear();
    }
}
