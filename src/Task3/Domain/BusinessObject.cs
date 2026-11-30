namespace FoodDiary.Domain;

// Правило проверки — отдельный объект, а не if по месту.
// Значение берётся через Func: правило читает актуальное состояние в момент Validate().
public abstract class Rule
{
    public abstract void Check(ValidationResult result);
}

public sealed class LengthRule : Rule
{
    private readonly string _field;
    private readonly Func<string?> _value;
    private readonly int _min;
    private readonly int _max;

    public LengthRule(string field, Func<string?> value, int min, int max)
    {
        _field = field;
        _value = value;
        _min = min;
        _max = max;
    }

    public override void Check(ValidationResult result)
    {
        string? value = _value();

        if (string.IsNullOrWhiteSpace(value))
        {
            result.Add(_field, "значение не заполнено");
            return;
        }

        int length = value.Trim().Length;

        if (length < _min || length > _max)
        {
            result.Add(_field, $"длина {length} вне диапазона {_min}..{_max}");
        }
    }
}

public sealed class RangeRule : Rule
{
    private readonly string _field;
    private readonly Func<decimal> _value;
    private readonly decimal _min;
    private readonly decimal _max;

    public RangeRule(string field, Func<decimal> value, decimal min, decimal max)
    {
        _field = field;
        _value = value;
        _min = min;
        _max = max;
    }

    public override void Check(ValidationResult result)
    {
        decimal value = _value();

        if (value < _min || value > _max)
        {
            result.Add(_field, $"значение {value} вне диапазона {_min}..{_max}");
        }
    }
}

// Базовый класс: регистрация правил + единый Validate().
// Именно этого требует задание — движок правил, доступный через базовый класс.
public abstract class BusinessObject
{
    private readonly List<Rule> _rules = new();

    public ValidationResult Validate()
    {
        var result = new ValidationResult();

        foreach (Rule rule in _rules)
        {
            rule.Check(result);
        }

        CheckBusinessRules(result);
        return result;
    }

    // Хук для проверок, которые не сводятся к длине или диапазону.
    protected virtual void CheckBusinessRules(ValidationResult result)
    {
    }

    protected void ValidateLength(string field, Func<string?> value, int min, int max) =>
        _rules.Add(new LengthRule(field, value, min, max));

    protected void ValidateRange(string field, Func<decimal> value, decimal min, decimal max) =>
        _rules.Add(new RangeRule(field, value, min, max));

    protected void AddRule(Rule rule) => _rules.Add(rule);
}
