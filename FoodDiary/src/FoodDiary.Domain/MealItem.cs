namespace FoodDiary.Domain;

// Порция продукта в приёме пищи: продукт + граммы.
// 100 г по умолчанию — прямо из задания.
public sealed class MealItem : BusinessObject
{
    public const decimal DefaultGrams = 100m;

    private decimal _grams;

    public MealItem(Product product, decimal grams = DefaultGrams)
    {
        Product = product ?? throw new ArgumentNullException(nameof(product));
        _grams = grams;

        ValidateRange(nameof(Grams), () => Grams, 1m, 2000m);
    }

    public Product Product { get; }

    public decimal Grams => _grams;

    public decimal Calories => Product.CaloriesFor(Grams);

    public decimal Protein => Product.ProteinFor(Grams);

    public decimal Fat => Product.FatPer100g * Grams / 100m;

    public decimal Carbs => Product.CarbsPer100g * Grams / 100m;

    // Изменение граммовки с проверкой и откатом: неверное значение не должно
    // оставлять объект в состоянии, которое не прошло правила.
    public ValidationResult SetGrams(decimal grams)
    {
        decimal previous = _grams;
        _grams = grams;

        ValidationResult result = Validate();

        if (!result.IsValid)
        {
            _grams = previous;
        }

        return result;
    }
}
