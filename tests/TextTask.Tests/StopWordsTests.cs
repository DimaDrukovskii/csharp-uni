using TextTask;

namespace TextTask.Tests;

public class StopWordsTests
{
    [Fact]
    public void Load_ReadsWordsSeparatedByLinesCommasAndTabs()
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, "The, cat\nand\tdog");

            HashSet<string> words = StopWords.Load(path);

            Assert.Equal(new[] { "and", "cat", "dog", "the" }, words.OrderBy(word => word, StringComparer.Ordinal));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_LowercasesEveryWord()
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, "THE Cat");

            Assert.Equal(new[] { "cat", "the" }, StopWords.Load(path).OrderBy(word => word, StringComparer.Ordinal));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_MergesSeveralFiles()
    {
        string first = Path.GetTempFileName();
        string second = Path.GetTempFileName();

        try
        {
            File.WriteAllText(first, "the");
            File.WriteAllText(second, "a");

            Assert.Equal(new[] { "a", "the" },
                StopWords.Load(first, second).OrderBy(word => word, StringComparer.Ordinal));
        }
        finally
        {
            File.Delete(first);
            File.Delete(second);
        }
    }

    [Fact]
    public void Load_ReturnsHashSetSoLookupIsConstantTime()
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, "the");

            Assert.IsType<HashSet<string>>(StopWords.Load(path));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
