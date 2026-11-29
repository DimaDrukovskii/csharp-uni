using ColorPaletteAnalyzer;

namespace ColorPaletteAnalyzer.Tests;

public class TextAnalyzerTests
{
    private readonly TextAnalyzer _analyzer = new();

    [Theory]
    [InlineData("A red sky.", "red")]
    [InlineData("The sky is bluish.", "bluish")]
    [InlineData("Golden leaves.", "golden")]
    [InlineData("reds", "red")]
    [InlineData("redden", "red")]
    [InlineData("reddened", "red")]
    [InlineData("reddish", "reddish")] // есть собственный ключ в ColorMap, поэтому длиннее корня
    [InlineData("redness", "red")]
    [InlineData("greening", "green")]
    public void AnalyzeText_FindsRootWithAllowedSuffix(string input, string expectedColor)
    {
        ColorMention mention = Assert.Single(_analyzer.AnalyzeText(input));

        Assert.Equal(expectedColor, mention.ColorName);
    }

    [Theory]
    [InlineData("redwood")]
    [InlineData("redox")]
    [InlineData("bluest")]
    [InlineData("goldfish")]
    [InlineData("brownie")]
    public void AnalyzeText_IgnoresWordsWithSuffixOutsideTheAllowList(string word)
    {
        Assert.Empty(_analyzer.AnalyzeText($"x {word} y"));
    }

    [Fact]
    public void AnalyzeText_KeepsOriginalWordAndItsPosition()
    {
        const string text = "White snow, black night.";

        List<ColorMention> mentions = _analyzer.AnalyzeText(text);

        Assert.Equal(2, mentions.Count);
        Assert.Equal("White", mentions[0].OriginalWord);
        Assert.Equal(0, mentions[0].Position);
        Assert.Equal("black", mentions[1].OriginalWord);
        Assert.Equal(text.IndexOf("black", StringComparison.Ordinal), mentions[1].Position);
    }

    [Fact]
    public void AnalyzeText_IsCaseInsensitive()
    {
        List<ColorMention> mentions = _analyzer.AnalyzeText("RED Red red");

        Assert.Equal(3, mentions.Count);
        Assert.All(mentions, mention => Assert.Equal("red", mention.ColorName));
    }

    [Fact]
    public void AnalyzeText_PrefersLongerRootSoGoldenIsNotGold()
    {
        List<ColorMention> mentions = _analyzer.AnalyzeText("gold golden");

        Assert.Equal(new[] { "gold", "golden" }, mentions.Select(mention => mention.ColorName));
    }

    [Fact]
    public void AnalyzeText_ReturnsEmptyListForTextWithoutColors()
    {
        Assert.Empty(_analyzer.AnalyzeText("Nothing to see here, just plain words."));
    }

    [Fact]
    public void AnalyzeText_MatchesOnlyLatinWords()
    {
        // Ограничение задокументировано тестом: корни в ColorMap английские,
        // регулярка слова — только [a-zA-Z]. Русское «красный» не найдётся.
        Assert.Empty(_analyzer.AnalyzeText("красный и белый"));
    }
}
