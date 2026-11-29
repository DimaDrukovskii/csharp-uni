using TextTask;

namespace TextTask.Tests;

public class TextParserTests
{
    [Fact]
    public void Parse_SplitsTextIntoSentences()
    {
        Text text = TextParser.Parse("Первое. Второе? Третье!");

        Assert.Equal(3, text.Sentences.Count);
    }

    [Fact]
    public void Parse_KeepsPunctuationAsSeparateTokens()
    {
        Sentence sentence = Assert.Single(TextParser.Parse("Cat, sleeps.").Sentences);

        Assert.Equal(new[] { "Cat", ",", "sleeps", "." }, sentence.Tokens.Select(token => token.Value));
    }

    [Fact]
    public void Parse_CountsOnlyWordsInWordCount()
    {
        Sentence sentence = Assert.Single(TextParser.Parse("Cat, sleeps.").Sentences);

        Assert.Equal(2, sentence.WordCount);
    }

    [Fact]
    public void Parse_KeepsApostropheInsideWord()
    {
        Sentence sentence = Assert.Single(TextParser.Parse("Don't stop.").Sentences);

        Assert.Equal(new[] { "Don't", "stop", "." }, sentence.Tokens.Select(token => token.Value));
    }

    [Fact]
    public void Parse_KeepsHyphenInsideWord()
    {
        Sentence sentence = Assert.Single(TextParser.Parse("well-known thing.").Sentences);

        Assert.Equal("well-known", sentence.Tokens[0].Value);
        Assert.Equal(2, sentence.WordCount);
    }

    [Fact]
    public void Parse_HandlesCyrillic()
    {
        Sentence sentence = Assert.Single(TextParser.Parse("Тихий Дон.").Sentences);

        Assert.Equal(new[] { "Тихий", "Дон", "." }, sentence.Tokens.Select(token => token.Value));
    }

    [Fact]
    public void Parse_SkipsChunksThatContainOnlyWhitespace()
    {
        Text text = TextParser.Parse("One.\n\n\n   Two.");

        Assert.Equal(2, text.Sentences.Count);
    }

    [Fact]
    public void Parse_SkipsSentencesMadeOnlyOfPunctuation()
    {
        // Разделители глав в «Монте-Кристо» выглядят как ".........".
        Text text = TextParser.Parse("One. ......... Two.");

        Assert.Equal(2, text.Sentences.Count);
        Assert.All(text.Sentences, sentence => Assert.True(sentence.WordCount > 0));
    }

    [Fact]
    public void Parse_AssignsOneBasedLineNumbersToWords()
    {
        Text text = TextParser.Parse("first line\nsecond line");

        int[] lines = text.Sentences.SelectMany(sentence => sentence.Words)
                                    .Select(word => word.Line)
                                    .ToArray();

        Assert.Equal(new[] { 1, 1, 2, 2 }, lines);
    }
}
