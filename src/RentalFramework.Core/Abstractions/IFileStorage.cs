namespace RentalFramework.Core.Abstractions;

public interface IFileStorage
{
    bool Exists(string path);

    string? ReadAllText(string path);

    void WriteAllText(string path, string content);
}
