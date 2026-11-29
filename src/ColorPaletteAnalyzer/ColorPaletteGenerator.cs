using System.Drawing;
using System.Drawing.Imaging;

namespace ColorPaletteAnalyzer;

// Рисование палитры — единственное место, где используется System.Drawing.
// На macOS нужен libgdiplus (`brew install mono-libgdiplus`), csproj копирует его в bin.
// Арифметика раскладки живёт отдельно в PaletteLayout и тестируется без GDI+.
public static class ColorPaletteGenerator
{
    private const int BorderSize = 4;

    public static void GeneratePalette(
        IReadOnlyList<ColorMention> mentions,
        string outputPath,
        int cellSize = 20,
        int cellsPerRow = 30,
        int rows = 30)
    {
        ArgumentNullException.ThrowIfNull(mentions);

        if (mentions.Count == 0)
        {
            throw new InvalidOperationException("There are no color mentions to visualize.");
        }

        if (cellSize <= 0 || cellsPerRow <= 0 || rows <= 0)
        {
            throw new ArgumentException("Cell size, cells per row and rows must be greater than zero.");
        }

        int gridCapacity = cellsPerRow * rows;

        var colorCounts = mentions
            .GroupBy(mention => mention.ColorName)
            .ToDictionary(group => group.Key, group => group.Count());

        // Перемешивание: без него сетка шла бы полосами от частого цвета к редкому.
        string[] shuffledGrid = PaletteLayout.Build(colorCounts, gridCapacity)
            .OrderBy(_ => Random.Shared.Next())
            .ToArray();

        using var bitmap = new Bitmap(
            BorderSize * 2 + cellsPerRow * cellSize,
            BorderSize * 2 + rows * cellSize);
        using var graphics = Graphics.FromImage(bitmap);

        graphics.Clear(Color.White);

        for (int i = 0; i < shuffledGrid.Length; i++)
        {
            int x = BorderSize + (i % cellsPerRow) * cellSize;
            int y = BorderSize + (i / cellsPerRow) * cellSize;

            Color color = ColorMap.Colors.GetValueOrDefault(shuffledGrid[i], Color.Gray);

            using var brush = new SolidBrush(color);
            graphics.FillRectangle(brush, x, y, cellSize - 1, cellSize - 1);
        }

        bitmap.Save(outputPath, ImageFormat.Png);
    }
}
