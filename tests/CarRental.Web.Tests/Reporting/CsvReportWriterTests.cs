using System.Text;
using CarRental.Web.Services.Reporting;
using Xunit;

namespace CarRental.Web.Tests.Reporting;

public sealed class CsvReportWriterTests
{
    private static string WriteCell(object? value)
    {
        var bytes = CsvReportWriter.Write(
            new[] { "Value" },
            new[] { new object?[] { value } });

        return Encoding.UTF8.GetString(bytes);
    }

    [Theory]
    [InlineData("=1+1")]
    [InlineData("+1+1")]
    [InlineData("-1+1")]
    [InlineData("@SUM(1)")]
    [InlineData("  =1+1")]
    [InlineData("\t=1+1")]
    [InlineData("\r=1+1")]
    [InlineData("\n=1+1")]
    public void DangerousFormula_IsNeutralized(string value)
    {
        var csv = WriteCell(value);

        Assert.Contains(
            "\"'" + value + "\"", csv);
    }

    [Fact]
    public void NormalText_IsPreserved()
    {
        Assert.Contains(
            "\"BMW X5\"", WriteCell("BMW X5"));
    }

    [Fact]
    public void Quotes_AreEscaped()
    {
        Assert.Contains(
            "\"BMW \"\"X5\"\"\"",
            WriteCell("BMW \"X5\""));
    }

    [Fact]
    public void Semicolon_RemainsInsideCell()
    {
        Assert.Contains(
            "\"BMW;Audi\"", WriteCell("BMW;Audi"));
    }

    [Fact]
    public void Decimal_UsesRomanianFormat()
    {
        Assert.Contains(
            "\"1250,50\"", WriteCell(1250.50m));
    }

    [Fact]
    public void NegativeDecimal_RemainsNumeric()
    {
        Assert.Contains(
            "\"-150,00\"", WriteCell(-150m));
    }

    [Fact]
    public void NullValue_ProducesEmptyCell()
    {
        Assert.Contains("\"\"", WriteCell(null));
    }

    [Fact]
    public void RomanianCharacters_ArePreserved()
    {
        Assert.Contains(
            "Inchiriere Timisoara",
            WriteCell("Inchiriere Timisoara"));

        Assert.Contains(
            "\u0218osea",
            WriteCell("\u0218osea"));
    }

    [Fact]
    public void Output_ContainsUtf8Bom()
    {
        var bytes = CsvReportWriter.Write(
            new[] { "Vehicle" },
            new[] { new object?[] { "BMW" } });

        Assert.Equal(
            new byte[] { 0xEF, 0xBB, 0xBF },
            bytes.Take(3).ToArray());
    }

    [Fact]
    public void Columns_UseSemicolonSeparator()
    {
        var bytes = CsvReportWriter.Write(
            new[] { "Vehicle", "Price" },
            new[] { new object?[] { "BMW", 250m } });

        var csv = Encoding.UTF8.GetString(bytes);

        Assert.Contains(
            "\"Vehicle\";\"Price\"", csv);

        Assert.Contains(
            "\"BMW\";\"250,00\"", csv);
    }
}
