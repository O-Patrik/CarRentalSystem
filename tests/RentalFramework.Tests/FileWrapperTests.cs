using RentalFramework.Core.Wrappers;
using Xunit;

namespace RentalFramework.Tests;

public class FileWrapperTests
{
    [Fact]
    public void Read_MissingFile_ReturnsNull()
    {
        var wrapper = new FileWrapper();

        string path = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid() + ".json");

        Assert.Null(wrapper.ReadAllText(path));
    }

    [Fact]
    public void WriteAndRead_ReturnsSavedContent()
    {
        var wrapper = new FileWrapper();

        string path = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid() + ".json");

        try
        {
            wrapper.WriteAllText(path, "First");
            wrapper.WriteAllText(path, "Second");

            Assert.True(wrapper.Exists(path));
            Assert.Equal("Second", wrapper.ReadAllText(path));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
