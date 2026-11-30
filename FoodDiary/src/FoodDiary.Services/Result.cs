namespace FoodDiary.Services;

// Результат операции для слоя представления: либо получилось, либо понятный текст ошибки.
// Исключения оставлены для того, что не должно случаться (битый файл, отсутствующий ресурс).
public sealed record Result(bool Ok, string? Error = null)
{
    public static Result Success { get; } = new(true);

    public static Result Fail(string error) => new(false, error);
}
