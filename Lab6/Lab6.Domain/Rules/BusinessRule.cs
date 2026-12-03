namespace Lab6.Domain.Rules;

public class BusinessRule
{
    private readonly Func<bool> _check;

    public BusinessRule(string property, string message, Func<bool> check)
    {
        Property = property;
        Message = message;
        _check = check;
    }

    public string Property { get; }
    public string Message { get; }

    public bool IsBroken()
    {
        return _check();
    }
}
