namespace FoodDiary.Domain;

// Уровень дневной активности. ARM — коэффициент, а не слагаемое:
// в задании написано «BMR + ARM», но при 1.2 это дало бы +1.2 ккал. Правильно — умножение.
public enum ActivityLevel
{
    Low,
    Normal,
    Average,
    High
}

public static class ActivityLevelExtensions
{
    public static decimal Arm(this ActivityLevel level) => level switch
    {
        ActivityLevel.Low => 1.2m,
        ActivityLevel.Normal => 1.375m,
        ActivityLevel.Average => 1.55m,
        ActivityLevel.High => 1.725m,
        _ => throw new ArgumentOutOfRangeException(nameof(level), level, "Неизвестный уровень активности")
    };

    public static string Title(this ActivityLevel level) => level switch
    {
        ActivityLevel.Low => "низкая",
        ActivityLevel.Normal => "обычная",
        ActivityLevel.Average => "средняя",
        ActivityLevel.High => "высокая",
        _ => level.ToString()
    };
}

// Профиль пользователя: вес, рост, возраст, активность, норма калорий.
public sealed class UserProfile : BusinessObject
{
    public UserProfile(decimal weightKg, decimal heightCm, decimal age, ActivityLevel activity)
    {
        WeightKg = weightKg;
        HeightCm = heightCm;
        Age = age;
        Activity = activity;

        ValidateRange(nameof(WeightKg), () => WeightKg, 30m, 300m);
        ValidateRange(nameof(HeightCm), () => HeightCm, 120m, 250m);
        ValidateRange(nameof(Age), () => Age, 10m, 100m);
    }

    public decimal WeightKg { get; }

    public decimal HeightCm { get; }

    public decimal Age { get; }

    public ActivityLevel Activity { get; }

    // Формула из задания (Миффлин–Сан Жеор).
    public decimal Bmr => 447.593m + 9.247m * WeightKg + 3.098m * HeightCm - 4.330m * Age;

    // Суточная норма: округление до целых ккал, чтобы на экране было «2 143», а не «2143.28».
    public decimal DailyNorm => decimal.Round(Bmr * Activity.Arm(), 0, MidpointRounding.AwayFromZero);
}
