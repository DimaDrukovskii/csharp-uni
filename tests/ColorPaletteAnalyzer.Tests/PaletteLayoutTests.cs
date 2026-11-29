using ColorPaletteAnalyzer;

namespace ColorPaletteAnalyzer.Tests;

public class PaletteLayoutTests
{
    [Fact]
    public void Build_SplitsCellsProportionallyToFrequency()
    {
        var counts = new Dictionary<string, int> { ["red"] = 75, ["blue"] = 25 };

        string[] grid = PaletteLayout.Build(counts, 100);

        Assert.Equal(75, grid.Count(cell => cell == "red"));
        Assert.Equal(25, grid.Count(cell => cell == "blue"));
    }

    [Fact]
    public void Build_FillsGridCompletelyWhenSharesDoNotDivideEvenly()
    {
        var counts = new Dictionary<string, int> { ["a"] = 1, ["b"] = 1, ["c"] = 1 };

        string[] grid = PaletteLayout.Build(counts, 10);

        Assert.Equal(10, grid.Length);
        Assert.DoesNotContain(grid, cell => string.IsNullOrEmpty(cell));
        // 10/3 округляется вверх до 4: два цвета получают по 4 клетки, третий — остаток.
        // Порядок цветов при равной частоте не гарантирован, поэтому сравниваем размеры групп.
        int[] groupSizes = grid.GroupBy(cell => cell)
                               .Select(group => group.Count())
                               .OrderBy(size => size)
                               .ToArray();

        Assert.Equal(new[] { 2, 4, 4 }, groupSizes);
    }

    [Fact]
    public void Build_GivesWholeGridToSingleColor()
    {
        var counts = new Dictionary<string, int> { ["only"] = 5 };

        string[] grid = PaletteLayout.Build(counts, 30);

        Assert.All(grid, cell => Assert.Equal("only", cell));
    }

    [Fact]
    public void Build_HandlesCapacityOfOne()
    {
        var counts = new Dictionary<string, int> { ["red"] = 2, ["blue"] = 1 };

        string[] grid = PaletteLayout.Build(counts, 1);

        Assert.Equal(new[] { "red" }, grid);
    }

    [Fact]
    public void Build_IsDeterministic()
    {
        var counts = new Dictionary<string, int> { ["red"] = 3, ["blue"] = 2 };

        Assert.Equal(PaletteLayout.Build(counts, 50), PaletteLayout.Build(counts, 50));
    }

    [Fact]
    public void Build_ThrowsOnEmptyCounts()
    {
        Assert.Throws<ArgumentException>(() => PaletteLayout.Build(new Dictionary<string, int>(), 10));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Build_ThrowsOnNonPositiveCapacity(int capacity)
    {
        var counts = new Dictionary<string, int> { ["red"] = 1 };

        Assert.Throws<ArgumentOutOfRangeException>(() => PaletteLayout.Build(counts, capacity));
    }
}
