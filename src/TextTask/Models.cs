using System.Text;
using System.Xml.Serialization;

namespace TextTask;

[XmlInclude(typeof(Word))]
[XmlInclude(typeof(Punctuation))]
public abstract class Token
{
    public string Value { get; set; } = string.Empty;
}

public class Word : Token
{
    private const string Vowels = "аеёиоуыэюяaeiou";

    // 1-based line number where this word was found. Needed for the concordance (Assignment 4).
    // Why [XmlIgnore]? It's parsing metadata, not part of the data the XML export from Assignment 3 defines.
    [XmlIgnore]
    public int Line { get; set; }

    // Why a method and not a property?
    // XmlSerializer may try to serialize a property without a setter. A method is never included in the XML at all.
    // Why check Length == 0? An empty word can appear after replacing it with an empty substring.
    public bool StartsWithConsonant()
    {
        if (Value.Length == 0)
        {
            return false;
        }
        char first = char.ToLowerInvariant(Value[0]);
        return char.IsLetter(first) && !Vowels.Contains(first);
    }
}

// A punctuation mark. One code unit: ".", "?", ",", "!" etc.
public class Punctuation : Token
{
}

public class Sentence
{
    // Why List<Token> and not List<Word>?
    // A sentence is a mix of words and marks. One list keeps the order of elements.
    public List<Token> Tokens { get; set; } = new();

    // [XmlIgnore] on every computed property: they are not needed in XML, and the serializer
    // should not touch them. Only Tokens is actual data in XML.
    [XmlIgnore]
    public IEnumerable<Word> Words => Tokens.OfType<Word>();

    [XmlIgnore]
    public int WordCount => Words.Count();

    // Sentence length — the number of characters in the string representation.
    // Why not word count? That's what WordCount is for. The assignment asks for length specifically.
    [XmlIgnore]
    public int Length => ToString().Length;

    // A question — the last token is "?". A sentence like "What?!" is not considered one,
    // because the last mark is "!". This is a deliberate decision, open for discussion.
    [XmlIgnore]
    public bool IsQuestion => Tokens.LastOrDefault() is Punctuation { Value: "?" };

    // Build the string: a space before a word, but not before a mark.
    // "Cat , sleeps ." would be wrong, so a space is only inserted before a Word.
    public override string ToString()
    {
        var sb = new StringBuilder();
        foreach (Token token in Tokens)
        {
            if (token is Word && sb.Length > 0)
            {
                sb.Append(' ');
            }
            sb.Append(token.Value);
        }
        return sb.ToString();
    }
}

// Text — a collection of sentences. All 7 operations from the assignment are methods of this class.
public class Text
{
    public List<Sentence> Sentences { get; set; } = new();

    // Task 1. Sentences ordered by increasing word count.
    // Why return IEnumerable instead of printing?
    // The model should know nothing about the console. The UI prints, the model hands back data.
    // Why the Select before OrderBy? WordCount is computed on every call (it walks the tokens).
    // OrderBy calls its key selector on every comparison, so sorting by a computed property
    // is O(n log n) recomputations. The Select computes each key exactly once.
    public IEnumerable<Sentence> OrderByWordCount() =>
        Sentences.Select(sentence => (sentence, key: sentence.WordCount))
                 .OrderBy(item => item.key)
                 .Select(item => item.sentence);

    // Task 2. Sentences ordered by increasing length in characters. Same Select trick as above.
    public IEnumerable<Sentence> OrderByLength() =>
        Sentences.Select(sentence => (sentence, key: sentence.Length))
                 .OrderBy(item => item.key)
                 .Select(item => item.sentence);

    // Task 3. Words of a given length across all question sentences, without duplicates.
    // Why ToLowerInvariant? "Cat" and "cat" are the same word. Distinct without this would count them as two.
    // Why Invariant and not ToLower()? Invariant does not depend on the system language (Turkish I, etc.).
    public IEnumerable<string> FindWordsInQuestions(int length) =>
        Sentences.Where(s => s.IsQuestion)
                 .SelectMany(s => s.Words)
                 .Where(w => w.Value.Length == length)
                 .Select(w => w.Value.ToLowerInvariant())
                 .Distinct();

    // Task 4. Remove words of a given length that start with a consonant.
    public void RemoveWordsStartingWithConsonant(int length) =>
        RemoveWords(w => w.Value.Length == length && w.StartsWithConsonant());

    // Shared removal logic for a word predicate. Empty sentences are cleaned up right here.
    private void RemoveWords(Func<Word, bool> shouldRemove)
    {
        foreach (Sentence sentence in Sentences)
        {
            sentence.Tokens.RemoveAll(t => t is Word w && shouldRemove(w));
        }
        RemoveEmptySentences();
    }

    // Task 5. Replace words of a given length in one sentence with a substring.
    // We return bool: false if no sentence exists at that index.
    // Why not throw? An invalid number is an expected input error, not a program failure.
    // Exceptions in C# are expensive and meant for situations that should not happen.
    public bool ReplaceWords(int sentenceIndex, int length, string replacement)
    {
        if (sentenceIndex < 0 || sentenceIndex >= Sentences.Count)
        {
            return false;
        }

        foreach (Word word in Sentences[sentenceIndex].Words.Where(w => w.Value.Length == length))
        {
            word.Value = replacement;
        }
        return true;
    }

    // Task 6. Remove stop words.
    // Why HashSet? Lookup is O(1). A list of thousands of stop words with Contains would be slow.
    public void RemoveStopWords(HashSet<string> stopWords) =>
        RemoveWords(w => stopWords.Contains(w.Value.ToLowerInvariant()));

    // A sentence with no words left (e.g. "Cat.", where "Cat" was removed) remains only as ".".
    // Such a sentence is meaningless, so we drop it.
    private void RemoveEmptySentences() =>
        Sentences.RemoveAll(s => s.WordCount == 0);

    // Task 7 (Assignment 4). Concordance: every word with its total occurrence count
    // and the set of (distinct, ordered) line numbers it appears on.
    // Why ToLowerInvariant on the key? "Piper" and "piper" are the same word in a concordance.
    // Why Dictionary for accumulation? O(1) lookup per word while scanning the whole text once.
    // Why SortedSet for lines? Automatically dedupes a word repeated on the same line and keeps
    // line numbers in ascending order, exactly what the assignment's output format needs.
    // Why SortedDictionary as the return type? The result must be listed alphabetically;
    // sorting is part of what a concordance IS, not a display choice left to the caller.
    public SortedDictionary<string, ConcordanceEntry> BuildConcordance()
    {
        var concordance = new Dictionary<string, ConcordanceEntry>();

        foreach (Word word in Sentences.SelectMany(s => s.Words))
        {
            string key = word.Value.ToLowerInvariant();

            if (!concordance.TryGetValue(key, out ConcordanceEntry? entry))
            {
                entry = new ConcordanceEntry();
                concordance[key] = entry;
            }

            entry.Count++;
            entry.Lines.Add(word.Line);
        }

        return new SortedDictionary<string, ConcordanceEntry>(concordance, StringComparer.Ordinal);
    }
}

// One entry of a concordance: how many times a word occurs in total, and on which lines.
public class ConcordanceEntry
{
    public int Count { get; set; }
    public SortedSet<int> Lines { get; } = new();
}
