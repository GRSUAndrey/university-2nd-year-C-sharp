namespace Lab6.Domain.Rules;

/// <summary>Base class for domain entities with explicit business-rule validation.</summary>
public abstract class BusinessObject
{
    protected virtual IEnumerable<BusinessRule> GetBusinessRules() => Array.Empty<BusinessRule>();

    public IReadOnlyList<string> Validate() => GetBusinessRules()
        .Where(rule => rule.IsBroken())
        .Select(rule => $"{rule.Property}: {rule.ErrorMessage}")
        .ToArray();

    public bool IsValid() => Validate().Count == 0;

    public void EnsureValid()
    {
        var errors = Validate();
        if (errors.Count > 0)
        {
            throw new DomainValidationException(errors);
        }
    }
}
