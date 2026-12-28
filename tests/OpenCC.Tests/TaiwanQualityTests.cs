using System.Runtime.CompilerServices;

using Xunit;

namespace OpenCC.Tests;

public class TaiwanQualityTests
{
    private static string Fixture([CallerFilePath] string source = "") =>
        Path.Combine(Path.GetDirectoryName(source)!, "taiwan-quality.tsv");

    [Fact]
    public void Fixture_CoversEveryTraditionalRoute() =>
        Assert.Equal(["t", "tw", "hk", "tw2", "twp", "tw2g"],
            File.ReadLines(Fixture()).Select(line => line.Split('\t')[0]).Distinct());

    [Theory]
    [InlineData("tw2", "t", "開發者的開發環境與競品", "開發者的開發環境與競品")]
    [InlineData("tw2", "hk", "開發者的開發環境與競品", "開發者的開發環境與競品")]
    [InlineData("twp", "t", "類別範本", "類模板")]
    [InlineData("jp", "t", "侠と蝉、反乱を放棄、遥かな猪", "俠と蟬、叛亂を拋棄、遙かな豬")]
    public void Converter_OtherSources_LeaveNoSimplifiedCharacters(
        string from, string to, string source, string expected) =>
        Assert.Equal(expected, OpenCC.Converter(new ConverterOptions(from, to))(source));

    [Theory]
    [InlineData("t")]
    [InlineData("tw")]
    [InlineData("hk")]
    [InlineData("tw2")]
    [InlineData("twp")]
    [InlineData("tw2g")]
    public void Converter_TaiwanQuality_IsConsistentAndIdempotent(string route)
    {
        var convert = OpenCC.Converter(new ConverterOptions("cn", route));
        foreach (var line in File.ReadLines(Fixture()))
        {
            var parts = line.Split('\t');
            if (parts[0] != route) continue;
            Assert.Equal(parts[2], convert(parts[1]));
            Assert.Equal(parts[2], convert(parts[2]));
            if (route is not ("tw2" or "twp" or "tw2g")) continue;
            Assert.DoesNotContain("賬", parts[2]);
            Assert.DoesNotContain("羣", parts[2]);
        }
    }
}