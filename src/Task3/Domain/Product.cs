namespace FoodDiary.Domain;

// Продукт каталога. Ровно то, что в задании: БЖУ и калории на 100 грамм.
public sealed class Product : BusinessObject
{
    public Product(string name, decimal caloriesPer100g, decimal proteinPer100g, decimal fatPer100g, decimal carbsPer100g)
    {
        Name = name;
        CaloriesPer100g = caloriesPer100g;
        ProteinPer100g = proteinPer100g;
        FatPer100g = fatPer100g;
        CarbsPer100g = carbsPer100g;

        ValidateLength(nameof(Name), () => Name, 2, 40);

        // 0 ккал допустим (вода), 900 — это уже чистый жир.
        ValidateRange(nameof(CaloriesPer100g), () => CaloriesPer100g, 0m, 900m);
        ValidateRange(nameof(ProteinPer100g), () => ProteinPer100g, 0m, 100m);
        ValidateRange(nameof(FatPer100g), () => FatPer100g, 0m, 100m);
        ValidateRange(nameof(CarbsPer100g), () => CarbsPer100g, 0m, 100m);
    }

    public string Name { get; }

    public decimal CaloriesPer100g { get; }

    public decimal ProteinPer100g { get; }

    public decimal FatPer100g { get; }

    public decimal CarbsPer100g { get; }

    // Сколько калорий в порции. Одна формула на весь проект.
    public decimal CaloriesFor(decimal grams) => CaloriesPer100g * grams / 100m;

    public decimal ProteinFor(decimal grams) => ProteinPer100g * grams / 100m;

    // Проверка «данные не врут»: калории должны сходиться с БЖУ (4/9/4 ккал на грамм).
    // Допуск 30% — реальные продукты расходятся из-за клетчатки, воды и алкоголя.
    protected override void CheckBusinessRules(ValidationResult result)
    {
        if (CaloriesPer100g == 0m)
        {
            return;
        }

        decimal fromMacros = ProteinPer100g * 4m + FatPer100g * 9m + CarbsPer100g * 4m;

        if (fromMacros == 0m)
        {
            return;
        }

        decimal deviation = Math.Abs(fromMacros - CaloriesPer100g) / CaloriesPer100g;

        if (deviation > 0.3m)
        {
            result.Add(nameof(CaloriesPer100g),
                $"калории {CaloriesPer100g} не сходятся с БЖУ (по макросам выходит {fromMacros:0})");
        }
    }
}
