namespace Lab6.Domain.Entities;

public sealed class Epicrisis
{
    public string PatientFullName { get; init; } = string.Empty;
    public DateTime PatientDateOfBirth { get; init; }
    public string PatientPhone { get; init; } = string.Empty;
    public string PatientAddress { get; init; } = string.Empty;
    public DateTime AdmissionDate { get; init; }
    public DateTime DischargeDate { get; init; }
    public string InitialDiagnosis { get; init; } = string.Empty;
    public string DepartmentName { get; init; } = string.Empty;
    public string AdmittingDoctorName { get; init; } = string.Empty;
    public string AttendingDoctorName { get; init; } = string.Empty;
    public IReadOnlyList<AppointmentSummary> CompletedAppointments { get; init; } = Array.Empty<AppointmentSummary>();
}

public sealed record AppointmentSummary(
    string Type,
    string Name,
    string Description,
    DateTime CreatedAt,
    string PerformedBy,
    DateTime? PerformedAt,
    string ExecutionNotes);
