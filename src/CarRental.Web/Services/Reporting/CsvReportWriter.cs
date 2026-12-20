using System.Globalization;
using System.Text;

namespace CarRental.Web.Services.Reporting;

public static class CsvReportWriter
{
    public static byte[] Write(
        IReadOnlyList<string> headers,
        IEnumerable<object?[]> rows)
    {
        var builder = new StringBuilder();

        builder.AppendLine(
            string.Join(";", headers.Select(Escape)));

        foreach (var row in rows)
        {
            if (row.Length != headers.Count)
                throw new ArgumentException(
                    "CSV column count mismatch.");

            builder.AppendLine(
                string.Join(";", row.Select(FormatCell)));
        }

        var encoding = new UTF8Encoding(true);

        return encoding.GetPreamble()
            .Concat(encoding.GetBytes(builder.ToString()))
            .ToArray();
    }

    private static string FormatCell(object? value)
    {
        var text = value switch
        {
            null => "",
            decimal number => number.ToString(
                "0.00", CultureInfo.GetCultureInfo("ro-RO")),
            IFormattable formattable => formattable.ToString(
                null, CultureInfo.InvariantCulture),
            _ => value.ToString() ?? ""
        };

        // Protect spreadsheet applications from formula injection.
        if (value is string &&
            text.TrimStart().Length > 0 &&
            "=+-@".Contains(text.TrimStart()[0]))
        {
            text = "'" + text;
        }

        if (value is string &&
            text.Length > 0 &&
            (text[0] == '\t' || text[0] == '\r' || text[0] == '\n'))
        {
            text = "'" + text;
        }

        return Escape(text);
    }

    private static string Escape(string value)
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
