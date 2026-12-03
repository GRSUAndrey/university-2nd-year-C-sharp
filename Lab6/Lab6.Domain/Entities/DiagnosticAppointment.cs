using Lab6.Domain.Rules;

namespace Lab6.Domain.Entities;

public sealed class DiagnosticAppointment : Appointment
{
    public string ExaminationName { get; set; } = string.Empty;

    protected override IEnumerable<BusinessRule> GetBusinessRules()
    {
        foreach (var rule in base.GetBusinessRules()) yield return rule;
        yield return new BusinessRule(nameof(ExaminationName), "Необходимо указать диагностическое исследование.", () => string.IsNullOrWhiteSpace(ExaminationName));
    }
}
