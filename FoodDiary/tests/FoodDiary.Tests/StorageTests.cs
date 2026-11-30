using FoodDiary.DataAccess;
using FoodDiary.Domain;

namespace FoodDiary.Tests;

public class StorageTests
{
    private static readonly string ValidCatalog = """
        <?xml version="1.0" encoding="utf-8"?>
        <catalog>
          <category name="Белки">
            <product name="Творог 5%" calories="121" protein="18" fat="5" carbs="3" />
            <product name="Тунец" calories="96" protein="22" fat="1" carbs="0" />
          </category>
          <category name="Овощи">
            <product name="Огурец" calories="15" protein="0.8" fat="0.1" carbs="2.8" />
          </category>
        </catalog>
        """;

    private static string WriteFile(string content)
    {
        string path = Path.GetTempFileName();
        File.WriteAllText(path, content);
        return path;
    }

    [Fact]
    public void Load_ReadsCategoriesAndProducts()
    {
        string path = WriteFile(ValidCatalog);

        try
        {
            IReadOnlyList<Category> categories = new CatalogStorage(path).Load();

            Assert.Equal(2, categories.Count);
            Assert.Equal(2, categories[0].Products.Count);
            Assert.Equal(121m, categories[0].Products[0].CaloriesPer100g);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void SaveThenLoad_KeepsAllData()
    {
        string path = WriteFile(ValidCatalog);

        try
        {
            var storage = new CatalogStorage(path);
            IReadOnlyList<Category> original = storage.Load();

            storage.Save(original);
            IReadOnlyList<Category> reloaded = storage.Load();

            Assert.Equal(original.Count, reloaded.Count);
            Assert.Equal(
                original.SelectMany(category => category.Products).Select(product => product.Name),
                reloaded.SelectMany(category => category.Products).Select(product => product.Name));
            Assert.Equal(96m, reloaded[0].Products[1].CaloriesPer100g);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_MissingFile_Throws()
    {
        var storage = new CatalogStorage(Path.Combine(Path.GetTempPath(), "нет-такого.xml"));

        StorageException exception = Assert.Throws<StorageException>(() => storage.Load());

        Assert.Contains("не найден", exception.Message);
    }

    [Fact]
    public void Load_NonNumericValue_ThrowsWithAttributeName()
    {
        string path = WriteFile("""
            <catalog>
              <category name="Белки">
                <product name="Творог" calories="много" protein="18" fat="5" carbs="3" />
              </category>
            </catalog>
            """);

        try
        {
            StorageException exception = Assert.Throws<StorageException>(() => new CatalogStorage(path).Load());

            Assert.Contains("calories", exception.Message);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_ProductBreakingRules_Throws()
    {
        // 500 ккал при БЖУ 1/1/1 — данные врут, те же правила, что и для ввода.
        string path = WriteFile("""
            <catalog>
              <category name="Белки">
                <product name="Врунишка" calories="500" protein="1" fat="1" carbs="1" />
              </category>
            </catalog>
            """);

        try
        {
            StorageException exception = Assert.Throws<StorageException>(() => new CatalogStorage(path).Load());

            Assert.Contains("Врунишка", exception.Message);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_DuplicateProduct_Throws()
    {
        string path = WriteFile("""
            <catalog>
              <category name="Белки">
                <product name="Творог" calories="121" protein="18" fat="5" carbs="3" />
                <product name="творог" calories="121" protein="18" fat="5" carbs="3" />
              </category>
            </catalog>
            """);

        try
        {
            Assert.Throws<StorageException>(() => new CatalogStorage(path).Load());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_BrokenXml_Throws()
    {
        string path = WriteFile("<catalog><category name=\"Белки\">");

        try
        {
            Assert.Throws<StorageException>(() => new CatalogStorage(path).Load());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_EmptyCatalog_Throws()
    {
        string path = WriteFile("<catalog></catalog>");

        try
        {
            Assert.Throws<StorageException>(() => new CatalogStorage(path).Load());
        }
        finally
        {
            File.Delete(path);
        }
    }
}
