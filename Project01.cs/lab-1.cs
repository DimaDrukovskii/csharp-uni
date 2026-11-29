using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Text.RegularExpressions;

namespace ColorPaletteAnalyzer;

public record ColorMention(string ColorName, int Position, string OriginalWord);

public static class ColorMap
{
    public static readonly Dictionary<string, Color> Colors =
        new(StringComparer.OrdinalIgnoreCase)
        {
            { "red", Color.Red }, { "crimson", Color.Crimson }, { "scarlet", Color.Red },
            { "ruby", Color.DarkRed }, { "reddish", Color.IndianRed },
            { "green", Color.Green }, { "emerald", Color.MediumSeaGreen }, { "olive", Color.Olive },
            { "lime", Color.LimeGreen }, { "greenish", Color.ForestGreen },
            { "blue", Color.Blue }, { "bluish", Color.CornflowerBlue }, { "azure", Color.Azure },
            { "navy", Color.Navy }, { "indigo", Color.Indigo }, { "turquoise", Color.Turquoise }, { "cyan", Color.Cyan },
            { "yellow", Color.Yellow }, { "gold", Color.Gold }, { "golden", Color.Goldenrod }, { "lemon", Color.LemonChiffon }, { "amber", Color.Orange },
            { "white", Color.White }, { "whitish", Color.WhiteSmoke }, { "ivory", Color.Ivory }, { "cream", Color.Cornsilk },
            { "black", Color.Black }, { "blackish", Color.DarkGray }, { "ebony", Color.Black },
            { "gray", Color.Gray }, { "grey", Color.Gray }, { "grayish", Color.DarkGray },
            { "greyish", Color.DarkGray }, { "silver", Color.Silver }, { "ash", Color.LightGray },
            { "purple", Color.Purple }, { "violet", Color.Violet }, { "lavender", Color.Lavender },
            { "lilac", Color.Lavender }, { "mauve", Color.MediumPurple },
            { "pink", Color.Pink }, { "rose", Color.RosyBrown }, { "rosy", Color.LightPink }, { "magenta", Color.Magenta },
            { "orange", Color.Orange }, { "tangerine", Color.DarkOrange }, { "copper", Color.FromArgb(184, 115, 51) },
            { "brown", Color.Brown }, { "brownish", Color.SaddleBrown }, { "chocolate", Color.Chocolate },
            { "tan", Color.Tan }, { "beige", Color.Beige }, { "bronze", Color.Peru }
        };
}

public class TextAnalyzer
{
    private static readonly Regex WordRegex = new(@"\b[a-zA-Z]+\b", RegexOptions.Compiled);
    
    // Sorted longest-first: "golden" before "gold" так "golden" совпадёт первым
    private static readonly string[] ColorRoots = ColorMap.Colors.Keys
        .OrderByDescending(k => k.Length)
        .ToArray();

    // Допустимые суффиксы и их комбинации
    private static readonly string[] Suffixes = 
    { 
        "", 
        "s", "es",                          // plurals: reds, oranges
        "ed", "ing", "er", "ers",           // verbs: reddened, greening, bluer
        "ish", "ness", "ly",                // adjectives/adverbs: reddish, greenness, bluely
        "ish", "ishly", "ishness",          // combinations
        "en", "ened", "ening",              // verbs: redden, reddened, reddening
        "en", "ens"                         // nouns: goldens (rare but possible)
    };

    public List<ColorMention> AnalyzeText(string text)
    {
        var mentions = new List<ColorMention>();

        foreach (Match match in WordRegex.Matches(text))
        {
            string word = match.Value;
            string? colorName = FindColor(word);

            if (colorName != null)
            {
                mentions.Add(new ColorMention(colorName, match.Index, word));
            }
        }

        return mentions;
    }

    // Ищет в word одно из color roots + допустимый суффикс
    private static string? FindColor(string word)
    {
        string wordLower = word.ToLowerInvariant();

        foreach (string root in ColorRoots)
        {
            if (!wordLower.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                continue;

            // Получаем остаток после root
            string remainder = wordLower[root.Length..];

            // Проверяем, что remainder это точно один из допустимых суффиксов
            if (Suffixes.Contains(remainder, StringComparer.OrdinalIgnoreCase))
            {
                return root;
            }
        }

        return null;
    }
}

public static class ColorPaletteGenerator
{
    private const int BorderSize = 4;

    public static void GeneratePalette(
        List<ColorMention> mentions,
        string outputPath,
        int cellSize = 20,
        int cellsPerRow = 30,
        int rows = 30)
    {
        if (mentions.Count == 0)
            throw new InvalidOperationException("There are no color mentions to visualize.");

        if (cellSize <= 0 || cellsPerRow <= 0 || rows <= 0)
            throw new ArgumentException("Cell size, cells per row and rows must be greater than zero.");

        int gridCapacity = cellsPerRow * rows;

        var colorCounts = mentions
            .GroupBy(m => m.ColorName)
            .ToDictionary(g => g.Key, g => g.Count());

        var grid = BuildGridByFrequency(colorCounts, gridCapacity);
        var shuffledGrid = grid.OrderBy(_ => Random.Shared.Next()).ToArray();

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

    private static string[] BuildGridByFrequency(Dictionary<string, int> colorCounts, int capacity)
    {
        var grid = new string[capacity];
        int totalMentions = colorCounts.Values.Sum();

        int cellIndex = 0;
        foreach (var (colorName, count) in colorCounts.OrderByDescending(x => x.Value))
        {
            int cellsForColor = (int)Math.Ceiling((double)count / totalMentions * capacity);
            cellsForColor = Math.Min(cellsForColor, capacity - cellIndex);

            for (int i = 0; i < cellsForColor && cellIndex < capacity; i++)
            {
                grid[cellIndex++] = colorName;
            }
        }

        if (cellIndex < capacity)
        {
            string mostFrequent = colorCounts.MaxBy(x => x.Value).Key;
            while (cellIndex < capacity)
                grid[cellIndex++] = mostFrequent;
        }

        return grid;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("==========================================");
        Console.WriteLine("And Quiet Flows the Don Color Palette Analyzer");
        Console.WriteLine("==========================================\n");

        string inputFile = args.Length > 0 ? args[0] : "quiet_don.txt";
        string outputFile = args.Length > 1 ? args[1] : "quiet_don_palette.png";

        try 
        {
            Console.WriteLine($"Reading file: {inputFile}");
            string text = File.ReadAllText(inputFile, Encoding.UTF8);
            Console.WriteLine($"Text size: {text.Length:N0} characters");

            Console.WriteLine("\nSearching for color terms...");
            var analyzer = new TextAnalyzer();
            List<ColorMention> mentions = analyzer.AnalyzeText(text);
            Console.WriteLine($"Color mentions found: {mentions.Count}");

            PrintStatistics(mentions);

            Console.WriteLine("\nGenerating color palette...");
            ColorPaletteGenerator.GeneratePalette(mentions, outputFile);
            Console.WriteLine($"Palette saved to: {outputFile}");

            Console.WriteLine("\nAnalysis completed successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }
    }

    static void PrintStatistics(List<ColorMention> mentions)
    {
        Console.WriteLine("\nTop color terms:");
        Console.WriteLine("------------------------------------------");

        foreach (var group in mentions
                     .GroupBy(mention => mention.ColorName)
                     .OrderByDescending(group => group.Count())
                     .Take(15))
        {
            Console.WriteLine($"{group.Key,-15} : {group.Count(),-5}");
        }
    }
}