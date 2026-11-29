using TextTask;

namespace TextTask.Tests;

public class SentenceTests
{
    [Fact]
    public void ToString_RestoresTextWithoutSpacesBeforePunctuation()
    {
        Sentence sentence = Assert.Single(TextParser.Parse("Cat, sleeps.").Sentences);

        Assert.Equal("Cat, sleeps.", sentence.ToString());
    }

    [Fact]
    public void Length_CountsCharactersOfRenderedSentence()
    {
        Sentence sentence = Assert.Single(TextParser.Parse("Cat, sleeps.").Sentences);

        Assert.Equal("Cat, sleeps.".Length, sentence.Length);
    }

    [Fact]
    public void IsQuestion_TrueWhenLastTokenIsQuestionMark()
    {
        Sentence sentence = Assert.Single(TextParser.Parse("Why?").Sentences);

        Assert.True(sentence.IsQuestion);
    }

    [Fact]
    public void IsQuestion_FalseWhenLastTokenIsNotQuestionMark()
    {
        Sentence sentence = Assert.Single(TextParser.Parse("What?!").Sentences);

        Assert.False(sentence.IsQuestion);
    }

    [Fact]
    public void IsQuestion_FalseForStatement()
    {
        Sentence sentence = Assert.Single(TextParser.Parse("Done.").Sentences);

        Assert.False(sentence.IsQuestion);
    }
}
