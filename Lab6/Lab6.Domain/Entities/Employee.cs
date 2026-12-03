using Lab6.Domain.Rules;

namespace Lab6.Domain.Entities;

public abstract class Employee : Person
{
    public Guid DepartmentId { get; set; }
    public string JobTitle { get; set; } = string.Empty;

    protected override IEnumerable<BusinessRule> GetBusinessRules()
    {
        foreach (var rule in base.GetBusinessRules()) yield return rule;
        yield return new BusinessRule(nameof(DepartmentId), "Для сотрудника необходимо указать отделение.", () => DepartmentId == Guid.Empty);
        yield return new BusinessRule(nameof(JobTitle), "Должность обязательна.", () => string.IsNullOrWhiteSpace(JobTitle));
    }
}
