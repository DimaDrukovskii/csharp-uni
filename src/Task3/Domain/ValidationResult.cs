namespace FoodDiary.Domain;

public sealed record ValidationError(string Field, string Message);

// Результат проверки. Валидация не бросает исключение: «вес 500 кг» — ошибка ввода,
// а не поломка программы.
public sealed class ValidationResult
{
    private readonly List<ValidationError> _errors = new();

    public IReadOnlyList<ValidationError> Errors => _errors;

    public bool IsValid => _errors.Count == 0;

    public void Add(string field, string message) => _errors.Add(new ValidationError(field, message));

    public void Merge(ValidationResult other) => _errors.AddRange(other._errors);

    public override string ToString() =>
        IsValid ? "OK" : string.Join("; ", _errors.Select(error => $"{error.Field}: {error.Message}"));
}
