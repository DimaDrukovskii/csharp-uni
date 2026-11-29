using TextTask;

namespace TextTask.Tests;

public class ConcordanceTests
{
    [Fact]
    public void BuildConcordance_CountsOccurrencesAndCollectsLineNumbers()
    {
        Text text = TextParser.Parse("a b a\nb a");

        SortedDictionary<string, ConcordanceEntry> concordance = text.BuildConcordance();

        Assert.Equal(3, concordance["a"].Count);
        Assert.Equal(new[] { 1, 2 }, concordance["a"].Lines);
        Assert.Equal(2, concordance["b"].Count);
    }

    [Fact]
    public void BuildConcordance_CountsAWordOncePerLine()
    {
        Text text = TextParser.Parse("piper piper piper.");

        ConcordanceEntry entry = text.BuildConcordance()["piper"];

        Assert.Equal(3, entry.Count);
        Assert.Equal(new[] { 1 }, entry.Lines);
    }

    [Fact]
    public void BuildConcordance_IsCaseInsensitive()
    {
        Text text = TextParser.Parse("Piper zulu piper.");

        SortedDictionary<string, ConcordanceEntry> concordance = text.BuildConcordance();

        Assert.Equal(2, concordance["piper"].Count);
    }

    [Fact]
    public void BuildConcordance_IsSortedAlphabetically()
    {
        Text text = TextParser.Parse("zulu alpha mike.");

        string[] keys = text.BuildConcordance().Keys.ToArray();

        Assert.Equal(new[] { "alpha", "mike", "zulu" }, keys);
    }

    [Fact]
    public void BuildConcordance_IgnoresPunctuation()
    {
        Text text = TextParser.Parse("Cat, cat!");

        Assert.Equal(new[] { "cat" }, text.BuildConcordance().Keys);
    }
}
