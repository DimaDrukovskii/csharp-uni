using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace TextTask;

public static class StopWords
{
    // A file can be "one word per line" or "word, word, word".
    // We split on any non-letter character, so both formats work.
    // Why \p{L} in Split and not just a space? Because splitting on space alone
    // would leave "cat," as a separate word with a trailing comma.
    public static HashSet<string> Load(params string[] paths)
    {
        var words = new HashSet<string>();

        foreach (string path in paths)
        {
            foreach (string word in Regex.Split(File.ReadAllText(path), @"[^\p{L}]+"))
            {
                if (word.Length > 0)
                {
                    words.Add(word.ToLowerInvariant());
                }
            }
        }

        return words;
    }
}

public static class XmlExporter
{
    // Why XmlSerializer and not manual string output?
    // The assignment requires serialization. Plus the serializer correctly escapes < > & and quotes,
    // while manual output breaks easily on text containing "&".
    public static void Save(Text text, string path)
    {
        var serializer = new XmlSerializer(typeof(Text));

        // Why using? The file closes even if an exception is thrown, so data gets written.
        // Why UTF8 explicitly? Otherwise Cyrillic text may be written using the system default encoding.
        using var writer = new StreamWriter(path, false, Encoding.UTF8);
        serializer.Serialize(writer, text);
    }
}
