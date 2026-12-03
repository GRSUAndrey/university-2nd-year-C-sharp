using Lab6.Domain.Rules;

namespace Lab6.Domain.Entities;

public sealed class Department : BusinessObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public override string ToString() => Name;

    protected override IEnumerable<BusinessRule> GetBusinessRules()
    {
        yield return new BusinessRule(nameof(Name), "Название отделения обязательно.", () => string.IsNullOrWhiteSpace(Name));
    }
}
