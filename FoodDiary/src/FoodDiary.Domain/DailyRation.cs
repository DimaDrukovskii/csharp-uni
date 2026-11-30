namespace FoodDiary.Domain;

// День питания — агрегат из трёх приёмов пищи по умолчанию.
// Пользователь может добавить «перекус», поэтому список, а не три поля.
public sealed class DailyRation : BusinessObject
{
    public static readonly IReadOnlyList<string> DefaultMeals = new[] { "Завтрак", "Обед", "Ужин" };

    private readonly List<Meal> _meals = new();

    public DailyRation(DateOnly date, IEnumerable<string>? mealNames = null)
    {
        Date = date;

        foreach (string mealName in mealNames ?? DefaultMeals)
        {
            _meals.Add(new Meal(mealName));
        }
    }

    public DateOnly Date { get; }

    public IReadOnlyList<Meal> Meals => _meals;

    public decimal Calories => _meals.Sum(meal => meal.Calories);

    public decimal Protein => _meals.Sum(meal => meal.Protein);

    public decimal Fat => _meals.Sum(meal => meal.Fat);

    public decimal Carbs => _meals.Sum(meal => meal.Carbs);

    // Сколько ещё можно съесть до нормы. Отрицательное значение — перебор.
    public decimal RemainingCalories(decimal norm) => norm - Calories;

    public decimal RemainingProtein(decimal proteinTarget) => proteinTarget - Protein;

    public Meal? FindMeal(string name) =>
        _meals.FirstOrDefault(meal =>
            string.Equals(meal.Name, name, StringComparison.OrdinalIgnoreCase));

    public Meal AddMeal(string name)
    {
        var meal = new Meal(name);
        _meals.Add(meal);
        return meal;
    }

    public bool RemoveMeal(string name)
    {
        Meal? meal = FindMeal(name);
        return meal is not null && _meals.Remove(meal);
    }

    public ValidationResult ValidateTree()
    {
        ValidationResult result = Validate();

        foreach (Meal meal in _meals)
        {
            result.Merge(meal.ValidateTree());
        }

        return result;
    }
}
