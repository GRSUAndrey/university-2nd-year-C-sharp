using Lab6.Domain.Rules;

namespace Lab6.Domain.Entities;

/// <summary>Electronic medical record (ЭМК) for one hospitalization episode.</summary>
public sealed class MedicalRecord : BusinessObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PatientId { get; set; }
    public DateTime AdmissionDate { get; set; } = DateTime.Now;
    public DateTime? DischargeDate { get; set; }
    public string InitialDiagnosis { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }
    public Guid AdmittingDoctorId { get; set; }
    public Guid AttendingDoctorId { get; set; }
    public List<Appointment> Appointments { get; set; } = new();

    public bool IsActive => DischargeDate is null;

    public void AddAppointment(Appointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        if (!IsActive) throw new InvalidOperationException("Нельзя добавлять назначения в закрытую ЭМК.");
        appointment.EnsureValid();
        if (Appointments.Any(item => item.Id == appointment.Id))
            throw new InvalidOperationException("Такое назначение уже существует в ЭМК.");
        Appointments.Add(appointment);
    }

    public Appointment GetAppointment(Guid appointmentId) => Appointments
        .FirstOrDefault(item => item.Id == appointmentId)
        ?? throw new KeyNotFoundException("Назначение не найдено в ЭМК.");

    protected override IEnumerable<BusinessRule> GetBusinessRules()
    {
        yield return new BusinessRule(nameof(PatientId), "Не указан пациент.", () => PatientId == Guid.Empty);
        yield return new BusinessRule(nameof(InitialDiagnosis), "Не указан диагноз при поступлении.", () => string.IsNullOrWhiteSpace(InitialDiagnosis));
        yield return new BusinessRule(nameof(DepartmentId), "Не указано отделение.", () => DepartmentId == Guid.Empty);
        yield return new BusinessRule(nameof(AdmittingDoctorId), "Не указан дежурный врач.", () => AdmittingDoctorId == Guid.Empty);
        yield return new BusinessRule(nameof(AttendingDoctorId), "Не указан лечащий врач.", () => AttendingDoctorId == Guid.Empty);
        yield return new BusinessRule(nameof(AdmissionDate), "Дата поступления не может быть позже даты выписки.", () => DischargeDate.HasValue && DischargeDate.Value < AdmissionDate);
    }
}
