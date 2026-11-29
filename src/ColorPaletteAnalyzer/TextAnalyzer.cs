using System.Text.RegularExpressions;

namespace ColorPaletteAnalyzer;

// Поиск цветовых упоминаний в тексте.
//
// Точное совпадение слова здесь не работает: в живом тексте цвет обрастает
// суффиксами — "reds", "redden", "reddened", "reddish", "redness". Поэтому
// слово разбирается как корень из ColorMap + допустимый суффикс из Suffixes.
public class TextAnalyzer
{
    // \b[a-zA-Z]+\b — только латинские слова: корни в ColorMap английские.
    private static readonly Regex WordRegex = new(@"\b[a-zA-Z]+\b", RegexOptions.Compiled);

    // Сортировка по убыванию длины: "golden" должен проверяться раньше "gold",
    // иначе "golden" разберётся как "gold" + "en".
    private static readonly string[] ColorRoots = ColorMap.Colors.Keys
        .OrderByDescending(k => k.Length)
        .ToArray();

    // Допустимые суффиксы после корня цвета.
    // "den/dened/dening" — это удвоение конечной согласной: red → redden, reddened, reddening.
    // Без них "reddened" не находился: после "red" оставалось "dened", а такого суффикса не было.
    private static readonly string[] Suffixes =
    {
        "",
        "s", "es",                          // plural: reds, oranges
        "ed", "ing", "er", "ers",           // verb: greening, bluer
        "ish", "ness", "ly",                // adjective/adverb: reddish, greenness, bluely
        "ishly", "ishness",                 // combinations
        "en", "ens", "ened", "ening",       // verb: blacken, blackened, blackening
        "den", "dens", "dened", "dening"    // verb with doubled consonant: redden, reddened
    };

    public List<ColorMention> AnalyzeText(string text)
    {
        var mentions = new List<ColorMention>();

        foreach (Match match in WordRegex.Matches(text))
        {
            string? colorName = FindColor(match.Value);

            if (colorName != null)
            {
                mentions.Add(new ColorMention(colorName, match.Index, match.Value));
            }
        }

        return mentions;
    }

    // Ищет в word корень цвета, после которого стоит только допустимый суффикс.
    // Возвращает null, если слово не про цвет: "redwood" отсеется (суффикса "wood" нет).
    private static string? FindColor(string word)
    {
        string wordLower = word.ToLowerInvariant();

        foreach (string root in ColorRoots)
        {
            if (!wordLower.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            string remainder = wordLower[root.Length..];

            if (Suffixes.Contains(remainder, StringComparer.OrdinalIgnoreCase))
            {
                return root;
            }
        }

        return null;
    }
}
