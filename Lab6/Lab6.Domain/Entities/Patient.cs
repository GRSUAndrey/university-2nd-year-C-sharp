using Lab6.Domain.Rules;

namespace Lab6.Domain.Entities;

public sealed class Patient : Person
{
    public string Address { get; set; } = string.Empty;

    public override string ToString() => FullName;

    protected override IEnumerable<BusinessRule> GetBusinessRules()
    {
        foreach (var rule in base.GetBusinessRules()) yield return rule;
        yield return new BusinessRule(nameof(Address), "Адрес пациента обязателен.", () => string.IsNullOrWhiteSpace(Address));
    }
}
