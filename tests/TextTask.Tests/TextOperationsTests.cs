using TextTask;

namespace TextTask.Tests;

public class TextOperationsTests
{
    [Fact]
    public void OrderByWordCount_SortsAscending()
    {
        Text text = TextParser.Parse("One. Two two. Three three three.");

        int[] counts = text.OrderByWordCount().Select(sentence => sentence.WordCount).ToArray();

        Assert.Equal(new[] { 1, 2, 3 }, counts);
    }

    [Fact]
    public void OrderByLength_SortsAscending()
    {
        Text text = TextParser.Parse("C c c. Bb bb. Aaa.");

        // OrderBy стабилен: две одинаковые по длине фразы сохраняют исходный порядок.
        string[] rendered = text.OrderByLength().Select(sentence => sentence.ToString()).ToArray();

        Assert.Equal(new[] { "Aaa.", "C c c.", "Bb bb." }, rendered);
    }

    [Fact]
    public void OrderByWordCount_DoesNotChangeTheOriginalOrder()
    {
        Text text = TextParser.Parse("Two two. One.");

        _ = text.OrderByWordCount().ToList();

        Assert.Equal("Two two.", text.Sentences[0].ToString());
        Assert.Equal("One.", text.Sentences[1].ToString());
    }

    [Fact]
    public void FindWordsInQuestions_ReturnsDistinctLowercasedWordsOfRequestedLength()
    {
        Text text = TextParser.Parse("Cat? Cat! Dog?");

        List<string> words = text.FindWordsInQuestions(3).ToList();

        Assert.Equal(new[] { "cat", "dog" }, words);
    }

    [Fact]
    public void FindWordsInQuestions_IgnoresNonQuestionSentences()
    {
        Text text = TextParser.Parse("Cat sat. Dog?");

        Assert.Equal(new[] { "dog" }, text.FindWordsInQuestions(3));
    }

    [Fact]
    public void RemoveWordsStartingWithConsonant_RemovesOnlyWordsOfRequestedLength()
    {
        Text text = TextParser.Parse("Cat ate apple.");

        text.RemoveWordsStartingWithConsonant(3);

        // "Cat" — длина 3, начинается с согласной: удалено.
        // "ate" — длина 3, но гласная. "apple" — другая длина.
        Assert.Equal("ate apple.", text.Sentences[0].ToString());
    }

    [Fact]
    public void RemoveWordsStartingWithConsonant_DropsSentencesLeftWithoutWords()
    {
        Text text = TextParser.Parse("Cat.");

        text.RemoveWordsStartingWithConsonant(3);

        Assert.Empty(text.Sentences);
    }

    [Fact]
    public void RemoveWordsStartingWithConsonant_KeepsSentenceThatStillHasWords()
    {
        Text text = TextParser.Parse("Cat ate.");

        text.RemoveWordsStartingWithConsonant(3);

        Assert.Equal("ate.", text.Sentences[0].ToString());
    }

    [Fact]
    public void ReplaceWords_ReplacesOnlyWordsOfRequestedLengthInOneSentence()
    {
        Text text = TextParser.Parse("Cat sat. Dog.");

        bool replaced = text.ReplaceWords(0, 3, "***");

        Assert.True(replaced);
        Assert.Equal("*** ***.", text.Sentences[0].ToString());
        Assert.Equal("Dog.", text.Sentences[1].ToString());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    [InlineData(99)]
    public void ReplaceWords_ReturnsFalseWhenSentenceIndexDoesNotExist(int index)
    {
        Text text = TextParser.Parse("Cat.");

        Assert.False(text.ReplaceWords(index, 3, "x"));
    }

    [Fact]
    public void ReplaceWords_WithEmptyReplacementProducesEmptyWordThatDoesNotBreakRendering()
    {
        Text text = TextParser.Parse("Cat sat.");

        Assert.True(text.ReplaceWords(0, 3, string.Empty));

        Assert.Equal(".", text.Sentences[0].ToString());
        Assert.Equal(2, text.Sentences[0].WordCount);
    }

    [Fact]
    public void RemoveStopWords_RemovesCaseInsensitively()
    {
        Text text = TextParser.Parse("The cat sat. The dog.");

        text.RemoveStopWords(new HashSet<string> { "the", "cat" });

        Assert.Equal("sat.", text.Sentences[0].ToString());
        Assert.Equal("dog.", text.Sentences[1].ToString());
    }
}
