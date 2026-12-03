using Lab6.Domain.Rules;

namespace Lab6.Domain.Entities;

public sealed class Doctor : Employee
{
    public string Specialty { get; set; } = string.Empty;
    public bool IsOnDuty { get; set; }

    public override string ToString() => $"{FullName} — {Specialty}";

    protected override IEnumerable<BusinessRule> GetBusinessRules()
    {
        foreach (var rule in base.GetBusinessRules()) yield return rule;
        yield return new BusinessRule(nameof(Specialty), "Специальность врача обязательна.", () => string.IsNullOrWhiteSpace(Specialty));
    }
}
