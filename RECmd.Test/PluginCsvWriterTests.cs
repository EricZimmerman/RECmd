using System.IO;
using CsvHelper;
using FluentAssertions;
using NUnit.Framework;

namespace RECmd.Test;

[TestFixture]
public class PluginCsvWriterTests
{
    private sealed class Row
    {
        public string Program { get; init; }
        public int Count { get; init; }
        public string BatchKeyPath { get; init; }
        public string BatchValueName { get; init; }
        public string BatchValueData1 { get; init; }
    }

    /// <summary>With --csvf the rows of every hive go to one file (#127)</summary>
    [Test]
    public void TheHivePathIsTheLastColumn()
    {
        var text = new StringWriter();
        using (var csv = CsvWriter.Create(text))
        {
            foreach (var hive in new[] { "user1.dat", "user2.dat" })
            {
                csv.WriteRecords(new object[] { new Row { Program = "a.exe", Count = 2, BatchKeyPath = "K", BatchValueName = "V", BatchValueData1 = "x" } },
                    new PluginCsvWriter(typeof(Row), hive));
            }
        }

        var lines = text.ToString().Split('\n', System.StringSplitOptions.TrimEntries | System.StringSplitOptions.RemoveEmptyEntries);
        lines.Should().Contain(l => l.EndsWith(",HivePath") && !l.Contains("BatchValueData"));
        lines.Should().ContainSingle(l => l.EndsWith(",user1.dat")).And.ContainSingle(l => l.EndsWith(",user2.dat"));
    }
}
