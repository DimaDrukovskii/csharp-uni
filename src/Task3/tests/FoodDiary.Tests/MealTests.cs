using FoodDiary.Domain;

namespace FoodDiary.Tests;

public class MealTests
{
    private static Product Chicken() => new("Куриная грудка", 165m, 31m, 3.6m, 0m);

    private static Product Rice() => new("Рис отварной", 116m, 2.2m, 0.5m, 25m);

    [Fact]
    public void NewItem_WeighsOneHundredGrams()
    {
        var item = new MealItem(Chicken());

        Assert.Equal(MealItem.DefaultGrams, item.Grams);
        Assert.Equal(165m, item.Calories);
    }

    [Fact]
    public void Grams_RecalculateEverything()
    {
        var item = new MealItem(Chicken(), 250m);

        Assert.Equal(412.5m, item.Calories);
        Assert.Equal(77.5m, item.Protein);
    }

    [Fact]
    public void SetGrams_TooMuch_RejectsAndRollsBack()
    {
        var item = new MealItem(Chicken(), 100m);

        ValidationResult result = item.SetGrams(5000m);

        Assert.False(result.IsValid);
        Assert.Equal(100m, item.Grams);
        Assert.Equal(165m, item.Calories);
    }

    [Fact]
    public void SetGrams_Valid_ChangesValue()
    {
        var item = new MealItem(Chicken(), 100m);

        Assert.True(item.SetGrams(150m).IsValid);
        Assert.Equal(150m, item.Grams);
    }

    [Fact]
    public void MealTotals_SumItems()
    {
        var lunch = new Meal("Обед");
        lunch.Add(new MealItem(Chicken(), 200m)); // 330 ккал
        lunch.Add(new MealItem(Rice(), 200m));    // 232 ккал

        Assert.Equal(562m, lunch.Calories);
        Assert.Equal(66.4m, lunch.Protein);
    }

    [Fact]
    public void RemoveAt_RemovesByIndexAndRejectsBadIndex()
    {
        var meal = new Meal("Обед");
        meal.Add(new MealItem(Chicken()));

        Assert.False(meal.RemoveAt(5));
        Assert.True(meal.RemoveAt(0));
        Assert.Empty(meal.Items);
    }

    [Fact]
    public void ValidateTree_CatchesBrokenItemInside()
    {
        var meal = new Meal("Обед");

        // Граммовка 0 — вне диапазона 1..2000. Добавили напрямую, минуя сервис.
        meal.Add(new MealItem(Chicken(), 0m));

        Assert.False(meal.ValidateTree().IsValid);
    }
}
