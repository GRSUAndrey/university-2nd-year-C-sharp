using System.Text.Json.Serialization;
using Lab6.Domain.Rules;

namespace Lab6.Domain.Entities;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$appointmentType")]
[JsonDerivedType(typeof(MedicationAppointment), "medication")]
[JsonDerivedType(typeof(DiagnosticAppointment), "diagnostic")]
[JsonDerivedType(typeof(PreventiveAppointment), "preventive")]
public abstract class Appointment : BusinessObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Description { get; set; } = string.Empty;
    public Guid PrescribedByDoctorId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsCompleted { get; set; }
    public Guid? PerformedByEmployeeId { get; set; }
    public DateTime? PerformedAt { get; set; }
    public string ExecutionNotes { get; set; } = string.Empty;

    public void MarkCompleted(Guid employeeId, DateTime performedAt, string notes)
    {
        if (IsCompleted) throw new InvalidOperationException("Назначение уже выполнено.");
        if (employeeId == Guid.Empty) throw new ArgumentException("Не указан сотрудник.", nameof(employeeId));
        IsCompleted = true;
        PerformedByEmployeeId = employeeId;
        PerformedAt = performedAt;
        ExecutionNotes = notes?.Trim() ?? string.Empty;
    }

    protected override IEnumerable<BusinessRule> GetBusinessRules()
    {
        yield return new BusinessRule(nameof(Description), "Описание назначения обязательно.", () => string.IsNullOrWhiteSpace(Description));
        yield return new BusinessRule(nameof(PrescribedByDoctorId), "Назначение должен создать врач.", () => PrescribedByDoctorId == Guid.Empty);
    }
}
