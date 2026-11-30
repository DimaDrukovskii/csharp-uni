using FoodDiary.Domain;

namespace FoodDiary.Tests;

public class ProductTests
{
    [Fact]
    public void ValidProduct_PassesValidation()
    {
        var chicken = new Product("Куриная грудка", 165m, 31m, 3.6m, 0m);

        Assert.True(chicken.Validate().IsValid);
    }

    [Fact]
    public void CaloriesFor_ScalesByGrams()
    {
        var chicken = new Product("Куриная грудка", 165m, 31m, 3.6m, 0m);

        Assert.Equal(330m, chicken.CaloriesFor(200m));
        Assert.Equal(62m, chicken.ProteinFor(200m));
    }

    [Fact]
    public void NegativeCalories_AreRejected()
    {
        var broken = new Product("Анти-еда", -5m, 0m, 0m, 0m);

        Assert.False(broken.Validate().IsValid);
    }

    [Fact]
    public void CaloriesThatDoNotMatchMacros_AreRejected()
    {
        // 500 ккал при БЖУ 1/1/1: по макросам выходит 17 ккал. Данные врут.
        var liar = new Product("Врунишка", 500m, 1m, 1m, 1m);

        ValidationResult result = liar.Validate();

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Field == nameof(Product.CaloriesPer100g));
    }

    [Fact]
    public void WaterWithoutCalories_IsAllowed()
    {
        var water = new Product("Вода", 0m, 0m, 0m, 0m);

        Assert.True(water.Validate().IsValid);
    }

    [Fact]
    public void TooLongName_IsRejected()
    {
        var product = new Product(new string('а', 50), 100m, 10m, 2m, 5m);

        Assert.Contains(product.Validate().Errors, error => error.Field == nameof(Product.Name));
    }
}
