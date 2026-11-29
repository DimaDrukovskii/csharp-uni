namespace ColorPaletteAnalyzer;

// Раскладка палитры — чистая арифметика без GDI+ и без Random.
// Вынесена из рисовальщика, чтобы покрывать её тестами на любой ОС:
// System.Drawing работает только на Windows, на macOS/Linux — через libgdiplus.
public static class PaletteLayout
{
    // Возвращает массив имён цветов длиной capacity.
    // Клеток на цвет — пропорционально его доле в тексте, с округлением вверх.
    // Ветки «добить остаток» здесь нет намеренно: сумма округлений вверх всегда
    // не меньше capacity, а clamp ниже не даёт выйти за границу. Проверено тестами.
    public static string[] Build(IReadOnlyDictionary<string, int> colorCounts, int capacity)
    {
        ArgumentNullException.ThrowIfNull(colorCounts);

        if (colorCounts.Count == 0)
        {
            throw new ArgumentException("There are no color mentions to visualize.", nameof(colorCounts));
        }

        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "Grid capacity must be greater than zero.");
        }

        var grid = new string[capacity];
        int totalMentions = colorCounts.Values.Sum();
        int cellIndex = 0;

        foreach ((string colorName, int count) in colorCounts.OrderByDescending(pair => pair.Value))
        {
            int cellsForColor = (int)Math.Ceiling((double)count / totalMentions * capacity);
            cellsForColor = Math.Min(cellsForColor, capacity - cellIndex);

            for (int i = 0; i < cellsForColor; i++)
            {
                grid[cellIndex++] = colorName;
            }

            if (cellIndex == capacity)
            {
                break;
            }
        }

        return grid;
    }
}
