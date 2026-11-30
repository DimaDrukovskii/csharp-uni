using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using FoodDiary.Domain;

namespace FoodDiary.DataAccess;

// Единственное место проекта, которое знает про файл и формат.
//
// Почему XDocument, а не XmlSerializer + DTO + маппер: формат маленький и стабильный,
// а DTO-слой здесь давал бы три класса ради перекладывания тех же полей.
// Домен при этом остаётся чистым: ему не нужны ни атрибуты, ни конструктор без параметров.
public sealed class CatalogStorage
{
    private readonly string _path;

    public CatalogStorage(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Путь к каталогу не задан", nameof(path));
        }

        _path = path;
    }

    public string Path => _path;

    public IReadOnlyList<Category> Load()
    {
        if (!File.Exists(_path))
        {
            throw new StorageException($"Файл каталога не найден: {System.IO.Path.GetFullPath(_path)}");
        }

        try
        {
            XDocument document = XDocument.Load(_path);
            return Parse(document);
        }
        // Ловим ровно ожидаемые ошибки файла. Всё остальное — баг, и оно должно вылететь наружу.
        catch (XmlException exception)
        {
            throw new StorageException($"XML каталога некорректен: {_path}", exception);
        }
        catch (IOException exception)
        {
            throw new StorageException($"Не удалось прочитать файл: {_path}", exception);
        }
    }

    public void Save(IEnumerable<Category> categories)
    {
        var document = new XDocument(
            new XElement("catalog",
                categories.Select(category =>
                    new XElement("category",
                        new XAttribute("name", category.Name),
                        category.Products.Select(product =>
                            new XElement("product",
                                new XAttribute("name", product.Name),
                                new XAttribute("calories", product.CaloriesPer100g),
                                new XAttribute("protein", product.ProteinPer100g),
                                new XAttribute("fat", product.FatPer100g),
                                new XAttribute("carbs", product.CarbsPer100g)))))));

        try
        {
            document.Save(_path);
        }
        catch (IOException exception)
        {
            throw new StorageException($"Не удалось записать каталог: {_path}", exception);
        }
        catch (UnauthorizedAccessException exception)
        {
            throw new StorageException($"Нет прав на запись: {_path}", exception);
        }
    }

    private static IReadOnlyList<Category> Parse(XDocument document)
    {
        XElement? root = document.Root
                         ?? throw new StorageException("В файле нет корневого элемента <catalog>");

        var categories = new List<Category>();

        foreach (XElement categoryElement in root.Elements("category"))
        {
            string categoryName = Attribute(categoryElement, "name");
            var category = new Category(categoryName);

            foreach (XElement productElement in categoryElement.Elements("product"))
            {
                var product = new Product(
                    Attribute(productElement, "name"),
                    Number(productElement, "calories"),
                    Number(productElement, "protein"),
                    Number(productElement, "fat"),
                    Number(productElement, "carbs"));

                // Данные из файла проверяются теми же правилами, что и ввод с клавиатуры:
                // файл — недоверенный источник, его могли править руками.
                ValidationResult validation = product.Validate();
                if (!validation.IsValid)
                {
                    throw new StorageException(
                        $"Продукт «{product.Name}» в категории «{categoryName}»: {validation}");
                }

                if (!category.Add(product))
                {
                    throw new StorageException(
                        $"В категории «{categoryName}» продукт «{product.Name}» указан дважды");
                }
            }

            categories.Add(category);
        }

        if (categories.Count == 0)
        {
            throw new StorageException("В каталоге нет ни одной категории");
        }

        return categories;
    }

    private static string Attribute(XElement element, string name) =>
        (string?)element.Attribute(name)
        ?? throw new StorageException($"У элемента <{element.Name}> нет атрибута {name}");

    // InvariantCulture: на русской локали "2.5" не должно превращаться в "25".
    private static decimal Number(XElement element, string name)
    {
        string raw = Attribute(element, name);

        if (!decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
        {
            throw new StorageException($"Атрибут {name}=\"{raw}\" у <{element.Name}> — не число");
        }

        return value;
    }
}
