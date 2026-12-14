namespace RentalFramework.Core.Abstractions;

public interface IConsoleService
{
    void Write(string message);

    void WriteLine(string message);

    string? ReadLine();

    string ReadSecret();

    void Clear();
}
