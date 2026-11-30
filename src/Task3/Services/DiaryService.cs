using FoodDiary.DataAccess;
using FoodDiary.Domain;

namespace FoodDiary.Services;

// Один сервис на всё приложение. Сценарии дня и каталога связаны, и дробить их
// на четыре класса ради «слоя сервисов» — лишняя работа: слой задание требует,
// а вот количество классов в нём — нет.
public sealed class DiaryService
{
    private readonly CatalogStorage _storage;
    private readonly List<Category> _categories = new();

    private UserProfile? _profile;
    private DailyRation? _day;

    public DiaryService(CatalogStorage storage)
    {
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));
    }

    public IReadOnlyList<Category> Categories => _categories;

    public UserProfile? Profile => _profile;

    public DailyRation? Day => _day;

    public Result LoadCatalog()
    {
        try
        {
            _categories.Clear();
            _categories.AddRange(_storage.Load());
            return Result.Success;
        }
        catch (StorageException exception)
        {
            // Ловим только ожидаемую ошибку файла: остальное — баг, пусть падает громко.
            return Result.Fail(exception.Message);
        }
    }

    public Result SaveCatalog()
    {
        try
        {
            _storage.Save(_categories);
            return Result.Success;
        }
        catch (StorageException exception)
        {
            return Result.Fail(exception.Message);
        }
    }

    public IEnumerable<Product> Search(string query)
    {
        string normalized = (query ?? string.Empty).Trim();

        if (normalized.Length == 0)
        {
            return _categories.SelectMany(category => category.Products);
        }

        return _categories
            .SelectMany(category => category.Products)
            .Where(product => product.Name.Contains(normalized, StringComparison.OrdinalIgnoreCase))
            .OrderBy(product => product.Name, StringComparer.OrdinalIgnoreCase);
    }

    public Result SetProfile(UserProfile profile)
    {
        ValidationResult validation = profile.Validate();

        if (!validation.IsValid)
        {
            return Result.Fail(validation.ToString());
        }

        _profile = profile;
        return Result.Success;
    }

    public Result CreateDay(DateOnly date)
    {
        _day = new DailyRation(date);
        return Result.Success;
    }

    // Главный сценарий приложения: положили продукт в приём пищи.
    public Result AddProduct(string mealName, Product product, decimal grams = MealItem.DefaultGrams)
    {
        if (_day is null)
        {
            return Result.Fail("Сначала создайте день");
        }

        Meal? meal = _day.FindMeal(mealName);
        if (meal is null)
        {
            return Result.Fail($"Приёма пищи «{mealName}» нет");
        }

        var item = new MealItem(product, grams);

        ValidationResult validation = item.Validate();
        if (!validation.IsValid)
        {
            return Result.Fail(validation.ToString());
        }

        meal.Add(item);
        return Result.Success;
    }

    public Result ChangeGrams(string mealName, int index, decimal grams)
    {
        if (_day is null)
        {
            return Result.Fail("Сначала создайте день");
        }

        Meal? meal = _day.FindMeal(mealName);
        if (meal is null)
        {
            return Result.Fail($"Приёма пищи «{mealName}» нет");
        }

        if (index < 0 || index >= meal.Items.Count)
        {
            return Result.Fail($"В приёме «{mealName}» нет позиции {index + 1}");
        }

        // Метод вернёт ошибку и откатит значение, если граммовка вне 1..2000.
        ValidationResult validation = meal.Items[index].SetGrams(grams);

        return validation.IsValid ? Result.Success : Result.Fail(validation.ToString());
    }

    public Result RemoveItem(string mealName, int index)
    {
        if (_day is null)
        {
            return Result.Fail("Сначала создайте день");
        }

        Meal? meal = _day.FindMeal(mealName);
        if (meal is null)
        {
            return Result.Fail($"Приёма пищи «{mealName}» нет");
        }

        return meal.RemoveAt(index)
            ? Result.Success
            : Result.Fail($"В приёме «{mealName}» нет позиции {index + 1}");
    }

    public DaySummary? BuildSummary()
    {
        if (_day is null)
        {
            return null;
        }

        decimal? norm = _profile?.DailyNorm;
        decimal? remaining = norm is null ? null : _day.RemainingCalories(norm.Value);

        return new DaySummary(
            _day.Date,
            _day.Calories,
            _day.Protein,
            _day.Fat,
            _day.Carbs,
            norm,
            remaining,
            remaining is null ? null : remaining < 0m);
    }

    // Подсказка «чем добрать». Ранжируем по белку на калорию — это и есть смысл:
    // при остатке 300 ккал выгоднее творог, чем батон.
    // Почему не считаем норму белка: она у всех разная, а калории — общая валюта.
    public IReadOnlyList<Suggestion> SuggestToFill(int take = 3)
    {
        decimal? remaining = BuildSummary()?.Remaining;

        if (remaining is null or <= 0m)
        {
            return Array.Empty<Suggestion>();
        }

        return _categories
            .SelectMany(category => category.Products)
            .Where(product => product.CaloriesPer100g > 0m)
            .Select(product => Portion(product, remaining.Value))
            .OrderByDescending(suggestion => suggestion.Protein / suggestion.Calories)
            .ThenByDescending(suggestion => suggestion.Protein)
            .Take(take)
            .ToList();
    }

    // Порция — до 300 г и не больше остатка калорий, шагом 10 г.
    private static Suggestion Portion(Product product, decimal remainingCalories)
    {
        decimal gramsByCalories = remainingCalories / product.CaloriesPer100g * 100m;
        decimal grams = Math.Min(gramsByCalories, 300m);
        grams = Math.Floor(grams / 10m) * 10m;

        if (grams < 10m)
        {
            grams = 10m;
        }

        return new Suggestion(
            product,
            grams,
            product.CaloriesFor(grams),
            product.ProteinFor(grams));
    }
}
