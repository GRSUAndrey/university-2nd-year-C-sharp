namespace Lab6.Domain.Rules;

public abstract class BusinessObject
{
    protected virtual IEnumerable<BusinessRule> GetBusinessRules()
    {
        return Array.Empty<BusinessRule>();
    }

    public IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();

        foreach (var rule in GetBusinessRules())
        {
            if (rule.IsBroken())
            {
                errors.Add($"{rule.Property}: {rule.Message}");
            }
        }

        return errors;
    }

    public bool IsValid()
    {
        return Validate().Count == 0;
    }

    public void EnsureValid()
    {
        var errors = Validate();

        if (errors.Count > 0)
        {
            throw new DomainValidationException(errors);
        }
    }
}
