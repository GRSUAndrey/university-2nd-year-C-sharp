namespace Lab6.Domain.Rules;

/// <summary>A named rule that reports whether a business object violates a condition.</summary>
public sealed class BusinessRule
{
    private readonly Func<bool> _isBroken;

    public BusinessRule(string property, string errorMessage, Func<bool> isBroken)
    {
        Property = property;
        ErrorMessage = errorMessage;
        _isBroken = isBroken ?? throw new ArgumentNullException(nameof(isBroken));
    }

    public string Property { get; }
    public string ErrorMessage { get; }
    public bool IsBroken() => _isBroken();
}
