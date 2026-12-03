using Lab6.Domain.Rules;

namespace Lab6.Domain.Entities;

public sealed class PreventiveAppointment : Appointment
{
    public string ProcedureName { get; set; } = string.Empty;

    protected override IEnumerable<BusinessRule> GetBusinessRules()
    {
        foreach (var rule in base.GetBusinessRules()) yield return rule;
        yield return new BusinessRule(nameof(ProcedureName), "Необходимо указать профилактическую процедуру.", () => string.IsNullOrWhiteSpace(ProcedureName));
    }
}
