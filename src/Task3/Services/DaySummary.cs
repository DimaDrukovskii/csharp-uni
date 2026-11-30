using FoodDiary.Domain;

namespace FoodDiary.Services;

// Подсказка «чем добрать остаток»: конкретный продукт и конкретная порция.
public sealed record Suggestion(Product Product, decimal Grams, decimal Calories, decimal Protein);

// Снимок дня для экрана. Считается один раз в сервисе, а не в каждом обработчике.
public sealed record DaySummary(
    DateOnly Date,
    decimal Calories,
    decimal Protein,
    decimal Fat,
    decimal Carbs,
    decimal? Norm,
    decimal? Remaining,
    bool? IsOver)
{
    public decimal RemainingPercent =>
        Norm is null or 0m ? 0m : Math.Round(Calories / Norm.Value * 100m, 0);

    public string RemainingText => Remaining switch
    {
        null => "норма не задана",
        >= 0m => $"осталось {Remaining:0} ккал",
        _ => $"перебор {-Remaining:0} ккал"
    };
}
