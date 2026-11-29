namespace ColorPaletteAnalyzer;

// Одно найденное упоминание цвета: какое слово, где оно стоит и что было в тексте.
// record выбран за бесплатные Equals/GetHashCode/ToString — в тестах это экономит силы.
public record ColorMention(string ColorName, int Position, string OriginalWord);
