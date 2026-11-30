using System.Text;
using FoodDiary.DataAccess;
using FoodDiary.Domain;
using FoodDiary.Services;

namespace DiaryDemo;

// Демо без интерфейса: показывает, что именно вернёт экран.
// Это не слой представления, а проверочный прогон логики.
internal static class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        string catalogPath = args.Length > 0 ? args[0] : ResolveCatalogPath();

        var service = new DiaryService(new CatalogStorage(catalogPath));

        Result load = service.LoadCatalog();
        if (!load.Ok)
        {
            Console.WriteLine($"Каталог не загружен: {load.Error}");
            return;
        }

        var profile = new UserProfile(70m, 175m, 30m, ActivityLevel.Average);
        service.SetProfile(profile);
        service.CreateDay(new DateOnly(2026, 7, 14));

        Console.WriteLine($"Профиль: 70 кг, 175 см, 30 лет, средняя активность");
        Console.WriteLine($"Норма: {profile.DailyNorm:0} ккал (BMR {profile.Bmr:0} × {profile.Activity.Arm()})");
        Console.WriteLine();

        Add(service, "Завтрак", "Яйцо куриное", 100m);
        Add(service, "Завтрак", "Хлеб цельнозерновой", 60m);
        Add(service, "Завтрак", "Сыр 45%", 30m);
        Add(service, "Обед", "Куриная грудка", 200m);
        Add(service, "Обед", "Гречка отварная", 200m);
        Add(service, "Обед", "Огурец", 100m);
        Add(service, "Ужин", "Творог 5%", 200m);
        Add(service, "Ужин", "Банан", 120m);

        PrintDay(service);
        PrintSuggestions(service);

        Console.WriteLine();
        Console.WriteLine("Демонстрация ошибок:");
        Console.WriteLine($"  граммовка 5000 г: {service.ChangeGrams("Обед", 0, 5000m).Error}");
        Console.WriteLine($"  несуществующий приём: {service.AddProduct("Ночь", service.Search("Яблоко").First()).Error}");
    }

    private static void Add(DiaryService service, string meal, string productName, decimal grams)
    {
        Product product = service.Search(productName).First();
        Result result = service.AddProduct(meal, product, grams);

        if (!result.Ok)
        {
            Console.WriteLine($"Не добавлено: {result.Error}");
        }
    }

    private static void PrintDay(DiaryService service)
    {
        DailyRation day = service.Day!;

        foreach (Meal meal in day.Meals)
        {
            Console.WriteLine($"[{meal.Name}] {meal.Calories:0} ккал, Б {meal.Protein:0} / Ж {meal.Fat:0} / У {meal.Carbs:0}");
            foreach (MealItem item in meal.Items)
            {
                Console.WriteLine($"   {item.Product.Name,-26} {item.Grams,4:0} г   {item.Calories,4:0} ккал");
            }
        }

        Console.WriteLine();
        DaySummary summary = service.BuildSummary()!;
        Console.WriteLine($"Итого: {summary.Calories:0} из {summary.Norm:0} ккал ({summary.RemainingPercent}%)");
        Console.WriteLine($"Б {summary.Protein:0} / Ж {summary.Fat:0} / У {summary.Carbs:0}   {summary.RemainingText}");
    }

    private static void PrintSuggestions(DiaryService service)
    {
        IReadOnlyList<Suggestion> suggestions = service.SuggestToFill();

        if (suggestions.Count == 0)
        {
            Console.WriteLine("Добрать нечего — норма закрыта.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Чем добрать остаток:");

        foreach (Suggestion suggestion in suggestions)
        {
            Console.WriteLine(
                $"   {suggestion.Product.Name,-26} {suggestion.Grams,4:0} г   " +
                $"{suggestion.Calories,4:0} ккал   белок {suggestion.Protein:0} г");
        }
    }

    private static string ResolveCatalogPath()
    {
        string local = Path.Combine("data", "catalog.xml");

        if (File.Exists(local))
        {
            return local;
        }

        // При запуске из другой папки берём копию, которую csproj положил в bin.
        return Path.Combine(AppContext.BaseDirectory, "data", "catalog.xml");
    }
}
