using FoodDiary.DataAccess;
using FoodDiary.Domain;
using FoodDiary.Services;

namespace FoodDiary.Tests;

public class DiaryServiceTests
{
    // Три продукта с разной «плотностью белка» — на них проверяем подсказки.
    private const string Catalog = """
        <catalog>
          <category name="Белки">
            <product name="Творог 5%" calories="121" protein="18" fat="5" carbs="3" />
          </category>
          <category name="Гарниры">
            <product name="Батон" calories="300" protein="8" fat="3" carbs="60" />
          </category>
          <category name="Овощи">
            <product name="Огурец" calories="15" protein="0.8" fat="0.1" carbs="2.8" />
          </category>
        </catalog>
        """;

    private static (DiaryService Service, string Path) Create()
    {
        string path = Path.GetTempFileName();
        File.WriteAllText(path, Catalog);

        var service = new DiaryService(new CatalogStorage(path));
        service.LoadCatalog();
        service.CreateDay(new DateOnly(2026, 7, 14));

        return (service, path);
    }

    private static Product Product(DiaryService service, string name) => service.Search(name).First();

    [Fact]
    public void LoadCatalog_ReadsAllProducts()
    {
        (DiaryService service, string path) = Create();

        try
        {
            Assert.Equal(3, service.Search(string.Empty).Count());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void AddProduct_UnknownMeal_Fails()
    {
        (DiaryService service, string path) = Create();

        try
        {
            Assert.False(service.AddProduct("Ночь", Product(service, "Творог")).Ok);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void AddProduct_DefaultsToOneHundredGrams()
    {
        (DiaryService service, string path) = Create();

        try
        {
            Assert.True(service.AddProduct("Завтрак", Product(service, "Творог")).Ok);

            MealItem item = Assert.Single(service.Day!.FindMeal("Завтрак")!.Items);
            Assert.Equal(100m, item.Grams);
            Assert.Equal(121m, item.Calories);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ChangeGrams_InvalidValue_KeepsPrevious()
    {
        (DiaryService service, string path) = Create();

        try
        {
            service.AddProduct("Завтрак", Product(service, "Творог"), 100m);

            Result result = service.ChangeGrams("Завтрак", 0, 5000m);

            Assert.False(result.Ok);
            Assert.Equal(100m, service.Day!.FindMeal("Завтрак")!.Items[0].Grams);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ChangeGrams_RecalculatesCalories()
    {
        (DiaryService service, string path) = Create();

        try
        {
            service.AddProduct("Завтрак", Product(service, "Творог"), 100m);
            service.ChangeGrams("Завтрак", 0, 150m);

            Assert.Equal(181.5m, service.Day!.Calories);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Summary_WithoutProfile_HasNoNorm()
    {
        (DiaryService service, string path) = Create();

        try
        {
            service.AddProduct("Завтрак", Product(service, "Творог"), 100m);

            DaySummary summary = service.BuildSummary()!;

            Assert.Equal(121m, summary.Calories);
            Assert.Null(summary.Norm);
            Assert.Null(summary.Remaining);
            Assert.Equal("норма не задана", summary.RemainingText);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Summary_WithProfile_ShowsRemaining()
    {
        (DiaryService service, string path) = Create();

        try
        {
            service.SetProfile(new UserProfile(70m, 175m, 30m, ActivityLevel.Average));
            service.AddProduct("Завтрак", Product(service, "Творог"), 100m);

            DaySummary summary = service.BuildSummary()!;

            Assert.Equal(2336m, summary.Norm);
            Assert.Equal(2215m, summary.Remaining);
            Assert.False(summary.IsOver);
            Assert.Equal("осталось 2215 ккал", summary.RemainingText);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Summary_OverNorm_IsFlagged()
    {
        (DiaryService service, string path) = Create();

        try
        {
            service.SetProfile(new UserProfile(70m, 175m, 30m, ActivityLevel.Average));
            service.AddProduct("Обед", Product(service, "Батон"), 1000m); // 3000 ккал

            DaySummary summary = service.BuildSummary()!;

            Assert.True(summary.IsOver);
            Assert.Contains("перебор", summary.RemainingText);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void SuggestToFill_RanksByProteinPerCalorie()
    {
        (DiaryService service, string path) = Create();

        try
        {
            service.SetProfile(new UserProfile(70m, 175m, 30m, ActivityLevel.Average));

            IReadOnlyList<Suggestion> suggestions = service.SuggestToFill();

            Assert.Equal("Творог 5%", suggestions[0].Product.Name);
            Assert.Equal(300m, suggestions[0].Grams);   // порция ограничена 300 г
            Assert.Equal(363m, suggestions[0].Calories);
            Assert.Equal(54m, suggestions[0].Protein);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void SuggestToFill_NeverExceedsRemainingCalories()
    {
        (DiaryService service, string path) = Create();

        try
        {
            // Норма 797 ккал, уже съедено 600 — остаётся 197.
            service.SetProfile(new UserProfile(30m, 120m, 100m, ActivityLevel.Low));
            service.AddProduct("Обед", Product(service, "Батон"), 200m);

            decimal remaining = service.BuildSummary()!.Remaining!.Value;
            Assert.Equal(197m, remaining);

            foreach (Suggestion suggestion in service.SuggestToFill())
            {
                Assert.True(suggestion.Calories <= remaining);
            }
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void SuggestToFill_ReturnsNothingWhenOverNorm()
    {
        (DiaryService service, string path) = Create();

        try
        {
            service.SetProfile(new UserProfile(70m, 175m, 30m, ActivityLevel.Average));
            service.AddProduct("Обед", Product(service, "Батон"), 2000m); // 6000 ккал

            Assert.Empty(service.SuggestToFill());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void RemoveItem_WorksByIndex()
    {
        (DiaryService service, string path) = Create();

        try
        {
            service.AddProduct("Завтрак", Product(service, "Творог"));

            Assert.True(service.RemoveItem("Завтрак", 0).Ok);
            Assert.Empty(service.Day!.FindMeal("Завтрак")!.Items);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
