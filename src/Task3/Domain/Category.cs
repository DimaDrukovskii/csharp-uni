namespace FoodDiary.Domain;

// Категория каталога: «Белки», «Гарниры», «Овощи»…
public sealed class Category : BusinessObject
{
    private readonly List<Product> _products = new();

    public Category(string name)
    {
        Name = name;
        ValidateLength(nameof(Name), () => Name, 2, 40);
    }

    public string Name { get; }

    public IReadOnlyList<Product> Products => _products;

    public bool Add(Product product)
    {
        // Дубликат по имени без учёта регистра: «Творог» и «творог» — один продукт.
        bool exists = _products.Any(existing =>
            string.Equals(existing.Name, product.Name, StringComparison.OrdinalIgnoreCase));

        if (exists)
        {
            return false;
        }

        _products.Add(product);
        return true;
    }

    public bool Remove(Product product) => _products.Remove(product);

    public Product? Find(string name) =>
        _products.FirstOrDefault(product =>
            string.Equals(product.Name, name, StringComparison.OrdinalIgnoreCase));
}
