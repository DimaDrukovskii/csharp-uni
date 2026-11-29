using System.Text;

namespace ColorPaletteAnalyzer;

// Точка входа: только ввод-вывод и печать статистики.
// Разбор текста — в TextAnalyzer, рисование — в ColorPaletteGenerator.
internal static class Program
{
    private static void Main(string[] args)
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

    private static void PrintStatistics(IReadOnlyList<ColorMention> mentions)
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
