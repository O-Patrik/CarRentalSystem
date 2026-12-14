using RentalFramework.Core.Abstractions;
using RentalFramework.Core.MVC;
using Xunit;

namespace RentalFramework.Tests;

public class ConsoleMenuTests
{
    private sealed class FakeConsole : IConsoleService
    {
        private readonly Queue<string?> _inputs;

        public List<string> Messages { get; } = new();

        public FakeConsole(params string?[] inputs)
        {
            _inputs = new Queue<string?>(inputs);
        }

        public void Write(string message)
        {
            Messages.Add(message);
        }

        public void WriteLine(string message)
        {
            Messages.Add(message);
        }

        public string? ReadLine()
        {
            return _inputs.Count > 0
                ? _inputs.Dequeue()
                : null;
        }

        public string ReadSecret()
        {
            return ReadLine() ?? "";
        }

        public void Clear()
        {
        }
    }

    [Fact]
    public void ValidOption_ExecutesAction()
    {
        var console = new FakeConsole("1", "0");
        var menu = new ConsoleMenu(console);

        bool executed = false;

        menu.Run("Test", new MenuItem[]
        {
            new("1", "Execute", () => executed = true)
        });

        Assert.True(executed);
    }

    [Fact]
    public void InvalidOption_DisplaysError()
    {
        var console = new FakeConsole("99", "0");
        var menu = new ConsoleMenu(console);

        menu.Run("Test", Array.Empty<MenuItem>());

        Assert.Contains("Invalid option.", console.Messages);
    }

    [Fact]
    public void Exit_DoesNotExecuteAction()
    {
        var console = new FakeConsole("0");
        var menu = new ConsoleMenu(console);

        bool executed = false;

        menu.Run("Test", new MenuItem[]
        {
            new("1", "Execute", () => executed = true)
        });

        Assert.False(executed);
    }
}
