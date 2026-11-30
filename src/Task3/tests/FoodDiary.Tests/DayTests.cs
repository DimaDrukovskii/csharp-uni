using FoodDiary.Domain;

namespace FoodDiary.Tests;

public class DayTests
{
    private static Product Chicken() => new("Куриная грудка", 165m, 31m, 3.6m, 0m);

    private static DailyRation Day() => new(new DateOnly(2026, 7, 14));

    [Fact]
    public void NewDay_HasThreeMeals()
    {
        Assert.Equal(new[] { "Завтрак", "Обед", "Ужин" }, Day().Meals.Select(meal => meal.Name));
    }

    [Fact]
    public void AddMeal_ExtendsTheDay()
    {
        DailyRation day = Day();

        day.AddMeal("Перекус");

        Assert.Equal(4, day.Meals.Count);
    }

    [Fact]
    public void Totals_SumAcrossMeals()
    {
        DailyRation day = Day();
        day.FindMeal("Завтрак")!.Add(new MealItem(Chicken(), 100m)); // 165
        day.FindMeal("Обед")!.Add(new MealItem(Chicken(), 200m));    // 330

        Assert.Equal(495m, day.Calories);
        Assert.Equal(93m, day.Protein);
    }

    [Fact]
    public void RemainingCalories_SubtractsFromNorm()
    {
        DailyRation day = Day();
        day.FindMeal("Обед")!.Add(new MealItem(Chicken(), 200m));

        Assert.Equal(2336m - 330m, day.RemainingCalories(2336m));
    }

    [Fact]
    public void RemainingCalories_GoesNegativeWhenOver()
    {
        DailyRation day = Day();
        day.FindMeal("Обед")!.Add(new MealItem(Chicken(), 2000m)); // 3300 ккал

        Assert.True(day.RemainingCalories(2336m) < 0m);
    }
}

public class ProfileTests
{
    [Fact]
    public void Bmr_MatchesFormula()
    {
        var profile = new UserProfile(70m, 175m, 30m, ActivityLevel.Average);

        Assert.Equal(1507.133m, profile.Bmr);
    }

    [Theory]
    [InlineData(ActivityLevel.Low, 1809)]
    [InlineData(ActivityLevel.Normal, 2072)]
    [InlineData(ActivityLevel.Average, 2336)]
    [InlineData(ActivityLevel.High, 2600)]
    public void DailyNorm_MultipliesByArm(ActivityLevel level, decimal expected)
    {
        var profile = new UserProfile(70m, 175m, 30m, level);

        Assert.Equal(expected, profile.DailyNorm);
    }

    [Fact]
    public void Norm_IsNotBmrPlusArm()
    {
        // В задании опечатка: «BMR + ARM». 1507 + 1.55 = 1508 — это не норма.
        var profile = new UserProfile(70m, 175m, 30m, ActivityLevel.Average);

        Assert.NotEqual(profile.Bmr + 1.55m, profile.DailyNorm);
    }

    [Fact]
    public void UnrealisticWeight_IsRejected()
    {
        Assert.False(new UserProfile(500m, 175m, 30m, ActivityLevel.Normal).Validate().IsValid);
    }
}
