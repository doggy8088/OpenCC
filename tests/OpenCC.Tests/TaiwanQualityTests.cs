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
    [InlineData("twp", "cn", "發布林姓男子照片，部分布林區塊，流螢光影", "发布林姓男子照片，部分布尔区块，流萤光影")]
    [InlineData("twp", "cn", "發布林口區公告，開發布林運算", "发布林口区公告，开发布尔运算")]
    [InlineData("hk", "cn", "螢光筆", "荧光笔")]
    [InlineData("tw", "cn", "螢光筆與螢幕，空氣污染，發布", "荧光笔与荧幕，空气污染，发布")]
    [InlineData("twp", "cn", "宣布林口區動工，螢光筆", "宣布林口区动工，荧光笔")]
    [InlineData("tw2", "cn", "雇主與濕氣，攀岩，虱目魚", "雇主与湿气，攀岩，虱目鱼")]
    [InlineData("tw", "cn", "點擊按鈕扣款，旋鈕扣緊，衣服鈕扣掉了", "点击按钮扣款，旋钮扣紧，衣服纽扣掉了")]
    [InlineData("twp", "cn", "人才回流，匯集，橋梁，拐杖，念書，合家", "人才回流，汇集，桥梁，拐杖，念书，合家")]
    [InlineData("tw", "cn", "寡占市場，市占率第一", "寡占市场，市占率第一")]
    [InlineData("tw", "cn", "頭髮還沒乾，一夜干，樹幹裂開", "头发还没干，一夜干，树干裂开")]
    [InlineData("twp", "cn", "國際游資湧入，乾海帶，不干我的事", "国际游资涌入，干海带，不干我的事")]
    [InlineData("twp", "cn", "餘震驚醒，每天都要塗，張震嶽", "余震惊醒，每天都要涂，张震岳")]
    [InlineData("tw", "cn", "占用、占有、獨占、周邊、周遭、周轉、家具、鏽蝕", "占用、占有、独占、周边、周遭、周转、家具、锈蚀")]
    [InlineData("twp", "cn", "一起出遊，剩餘兩天，占用周轉金", "一起出游，剩余两天，占用周转金")]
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