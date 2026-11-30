namespace FoodDiary.Domain;

// Приём пищи: «Завтрак», «Обед», «Ужин» — список порций и итоги.
public sealed class Meal : BusinessObject
{
    private readonly List<MealItem> _items = new();

    public Meal(string name)
    {
        Name = name;
        ValidateLength(nameof(Name), () => Name, 2, 30);
    }

    public string Name { get; }

    public IReadOnlyList<MealItem> Items => _items;

    // Итоги вычисляются, а не хранятся: нечему устареть при изменении граммовки.
    public decimal Calories => _items.Sum(item => item.Calories);

    public decimal Protein => _items.Sum(item => item.Protein);

    public decimal Fat => _items.Sum(item => item.Fat);

    public decimal Carbs => _items.Sum(item => item.Carbs);

    public void Add(MealItem item) => _items.Add(item);

    public bool RemoveAt(int index)
    {
        if (index < 0 || index >= _items.Count)
        {
            return false;
        }

        _items.RemoveAt(index);
        return true;
    }

    public ValidationResult ValidateTree()
    {
        ValidationResult result = Validate();

        foreach (MealItem item in _items)
        {
            result.Merge(item.Validate());
        }

        return result;
    }
}
