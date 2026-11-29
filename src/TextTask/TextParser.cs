using System.Text.RegularExpressions;

namespace TextTask;

// Parser 2 from the assignment: read the whole file and split it with regular expressions.
// Why not character-by-character (parser 1)? Shorter, clearer, and regex already handles Unicode.
public static class TextParser
{
    // A sentence — everything up to and including a terminator (. ! ?).
    // Question: what about "e.g."? The period splits the sentence. This is a known limitation,
    // worth mentioning during defense.
    private static readonly Regex SentenceRegex = new(@"[^.!?]+[.!?]*");

    // A token is either a word (letters/digits, possibly with an inner apostrophe or hyphen)
    // or a single punctuation mark.
    // Why named groups (word / punct)? This way there's no need to check the first character
    // to tell a word from a mark — the group already tells us.
    // Why \p{L}? It matches any letter, Cyrillic or Latin. [a-zA-Z] would miss Cyrillic.
    // Why the (?:['’-][\p{L}\p{N}]+)* tail? Without it "don't" became don + ' + t,
    // and "well-known" — two words. An apostrophe inside a word is part of the word;
    // a leading/trailing one (quote) is still punctuation.
    private static readonly Regex TokenRegex =
        new(@"(?<word>[\p{L}\p{N}]+(?:['’-][\p{L}\p{N}]+)*)|(?<punct>[^\p{L}\p{N}\s])");

    public static Text Parse(string content)
    {
        var text = new Text();

        // Offsets (into content) where each line starts. Needed to turn a token's absolute
        // position in the file into a 1-based line number for the concordance (Assignment 4).
        int[] lineStarts = ComputeLineStarts(content);

        foreach (Match sentenceMatch in SentenceRegex.Matches(content))
        {
            Sentence sentence = ParseSentence(sentenceMatch.Value, sentenceMatch.Index, lineStarts);

            // Пустой кусок (только пробелы и переводы строк) и «предложение» из одних
            // точек (в «Монте-Кристо» такие разделители глав) отбрасываем: без слов
            // оно бесполезно для всех пунктов меню и только мусорит в сортировках.
            if (sentence.WordCount > 0)
            {
                text.Sentences.Add(sentence);
            }
        }

        return text;
    }

    private static Sentence ParseSentence(string raw, int baseOffset, int[] lineStarts)
    {
        var sentence = new Sentence();

        foreach (Match tokenMatch in TokenRegex.Matches(raw))
        {
            if (tokenMatch.Groups["word"].Success)
            {
                int line = GetLineNumber(lineStarts, baseOffset + tokenMatch.Index);
                sentence.Tokens.Add(new Word { Value = tokenMatch.Value, Line = line });
            }
            else
            {
                sentence.Tokens.Add(new Punctuation { Value = tokenMatch.Value });
            }
        }

        return sentence;
    }

    // Index 0 is always a line start. Every position right after a '\n' starts the next line.
    private static int[] ComputeLineStarts(string content)
    {
        var starts = new List<int> { 0 };
        for (int i = 0; i < content.Length; i++)
        {
            if (content[i] == '\n')
            {
                starts.Add(i + 1);
            }
        }
        return starts.ToArray();
    }

    // Binary search for the line that contains charIndex. BinarySearch returns the bitwise
    // complement of the next larger element when there's no exact match — that complement
    // minus 1 is the index of the line this offset falls into.
    private static int GetLineNumber(int[] lineStarts, int charIndex)
    {
        int index = Array.BinarySearch(lineStarts, charIndex);
        if (index < 0)
        {
            index = ~index - 1;
        }
        return index + 1; // Lines are 1-based for the user-facing output.
    }
}
