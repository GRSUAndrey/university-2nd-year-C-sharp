using Lab6.Domain.Enums;
using Lab6.Domain.Rules;

namespace Lab6.Domain.Entities;

public sealed class MedicationAppointment : Appointment
{
    public MedicationForm Form { get; set; }
    public string MedicationName { get; set; } = string.Empty;
    public int InjectionCount { get; set; }
    public string Dosage { get; set; } = string.Empty;
    public int DurationDays { get; set; }

    protected override IEnumerable<BusinessRule> GetBusinessRules()
    {
        foreach (var rule in base.GetBusinessRules()) yield return rule;
        yield return new BusinessRule(nameof(MedicationName), "Название препарата обязательно.", () => string.IsNullOrWhiteSpace(MedicationName));
        yield return new BusinessRule(nameof(InjectionCount), "Количество инъекций должно быть больше нуля.", () => Form == MedicationForm.Injection && InjectionCount <= 0);
        yield return new BusinessRule(nameof(Dosage), "Для таблеток необходимо указать дозировку.", () => Form == MedicationForm.Tablets && string.IsNullOrWhiteSpace(Dosage));
        yield return new BusinessRule(nameof(DurationDays), "Для таблеток количество дней должно быть больше нуля.", () => Form == MedicationForm.Tablets && DurationDays <= 0);
    }
}
