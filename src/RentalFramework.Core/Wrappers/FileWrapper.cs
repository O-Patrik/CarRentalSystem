using RentalFramework.Core.Abstractions;

namespace RentalFramework.Core.Wrappers;

public sealed class FileWrapper : IFileStorage
{
    public bool Exists(string path)
    {
        return File.Exists(path);
    }

    public string? ReadAllText(string path)
    {
        try
        {
            return File.ReadAllText(path);
        }
        catch (FileNotFoundException)
        {
            return null;
        }
        catch (DirectoryNotFoundException)
        {
            return null;
        }
    }

    public void WriteAllText(string path, string content)
    {
        string fullPath = Path.GetFullPath(path);

        string directory = Path.GetDirectoryName(fullPath)!;

        Directory.CreateDirectory(directory);

        string temporaryPath =
            fullPath + "." + Guid.NewGuid() + ".tmp";

        try
        {
            File.WriteAllText(temporaryPath, content);

            File.Move(temporaryPath, fullPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }
}
