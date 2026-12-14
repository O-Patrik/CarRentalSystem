using RentalFramework.Core.Abstractions;

namespace RentalFramework.Core.MVC;

public sealed class ConsoleMenu
{
    private readonly IConsoleService _console;

    public ConsoleMenu(IConsoleService console)
    {
        _console = console;
    }

    public void Run(
        string title,
        IReadOnlyList<MenuItem> items)
    {
        if (items.Any(item =>
            string.IsNullOrWhiteSpace(item.Key) ||
            item.Key == "0"))
        {
            throw new ArgumentException("Invalid menu key.");
        }

        var options = items.ToDictionary(
            item => item.Key,
            StringComparer.OrdinalIgnoreCase);

        while (true)
        {
            _console.WriteLine("");
            _console.WriteLine("==============================");
            _console.WriteLine(title);
            _console.WriteLine("==============================");

            foreach (var item in items)
            {
                _console.WriteLine(
                    $"{item.Key}. {item.Label}");
            }

            _console.WriteLine("0. Exit / Back");
            _console.Write("Select an option: ");

            string? input = _console.ReadLine()?.Trim();

            if (input is null || input == "0")
                return;

            if (options.TryGetValue(input, out var selected))
            {
                selected.Execute();
            }
            else
            {
                _console.WriteLine("Invalid option.");
            }
        }
    }
}
