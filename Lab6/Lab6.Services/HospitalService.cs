using System.Text;
using Lab6.Domain.Entities;
using Lab6.Domain.Enums;

namespace Lab6.Services;

/// <summary>Application facade. The presentation layer calls this service and never accesses DAOs directly.</summary>
public sealed class HospitalService
{
    private readonly IHospitalRepository _repository;

    public HospitalService(IHospitalRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public IReadOnlyList<Department> GetDepartments() => _repository.GetDepartments();
    public IReadOnlyList<Doctor> GetDoctors() => _repository.GetDoctors();
    public IReadOnlyList<Doctor> GetOnDutyDoctors() => _repository.GetDoctors().Where(d => d.IsOnDuty).ToArray();
    public IReadOnlyList<Doctor> GetDoctorsByDepartment(Guid departmentId) => _repository.GetDoctors().Where(d => d.DepartmentId == departmentId).ToArray();
    public IReadOnlyList<Nurse> GetNursesByDepartment(Guid departmentId) => _repository.GetNurses().Where(n => n.DepartmentId == departmentId).ToArray();
    public IReadOnlyList<Patient> GetPatients() => _repository.GetPatients();
    public IReadOnlyList<MedicalRecord> GetMedicalRecords() => _repository.GetMedicalRecords();
    public IReadOnlyList<MedicalRecord> GetOpenMedicalRecords() => _repository.GetMedicalRecords().Where(r => r.IsActive).ToArray();
    public MedicalRecord? GetMedicalRecord(Guid id) => _repository.GetMedicalRecord(id);
    public Patient? GetPatient(Guid id) => _repository.GetPatient(id);
    public Department? GetDepartment(Guid id) => _repository.GetDepartment(id);
    public Doctor? GetDoctor(Guid id) => _repository.GetDoctor(id);

    /// <summary>Registers a patient, records the initial examination, creates an EMR and assigns a department doctor.</summary>
    public MedicalRecord AdmitPatient(
        Patient patient,
        Guid departmentId,
        Guid admittingDoctorId,
        Guid attendingDoctorId,
        string initialDiagnosis)
    {
        ArgumentNullException.ThrowIfNull(patient);
        patient.EnsureValid();

        var department = _repository.GetDepartment(departmentId)
            ?? throw new InvalidOperationException("Выбранное отделение не найдено.");
        var admittingDoctor = _repository.GetDoctor(admittingDoctorId)
            ?? throw new InvalidOperationException("Дежурный врач не найден.");
        if (!admittingDoctor.IsOnDuty)
            throw new InvalidOperationException("Первичный осмотр должен проводить дежурный врач.");

        var attendingDoctor = _repository.GetDoctor(attendingDoctorId)
            ?? throw new InvalidOperationException("Лечащий врач не найден.");
        if (attendingDoctor.DepartmentId != department.Id)
            throw new InvalidOperationException("Лечащий врач должен работать в выбранном отделении.");
        if (_repository.GetActiveMedicalRecordByPatient(patient.Id) is not null)
            throw new InvalidOperationException("У пациента уже есть открытая ЭМК.");

        var record = new MedicalRecord
        {
            PatientId = patient.Id,
            AdmissionDate = DateTime.Now,
            InitialDiagnosis = initialDiagnosis?.Trim() ?? string.Empty,
            DepartmentId = department.Id,
            AdmittingDoctorId = admittingDoctor.Id,
            AttendingDoctorId = attendingDoctor.Id
        };
        record.EnsureValid();

        _repository.SavePatient(patient);
        _repository.SaveMedicalRecord(record);
        return record;
    }

    public MedicalRecord CreateMedicationAppointment(
        Guid recordId,
        Guid doctorId,
        MedicationForm form,
        string medicationName,
        string description,
        int injectionCount = 0,
        string dosage = "",
        int durationDays = 0)
    {
        var appointment = new MedicationAppointment
        {
            Form = form,
            MedicationName = medicationName?.Trim() ?? string.Empty,
            Description = description?.Trim() ?? string.Empty,
            InjectionCount = injectionCount,
            Dosage = dosage?.Trim() ?? string.Empty,
            DurationDays = durationDays,
            PrescribedByDoctorId = doctorId
        };
        return AddAppointment(recordId, doctorId, appointment);
    }

    public MedicalRecord CreateDiagnosticAppointment(Guid recordId, Guid doctorId, string examinationName, string description)
    {
        var appointment = new DiagnosticAppointment
        {
            ExaminationName = examinationName?.Trim() ?? string.Empty,
            Description = description?.Trim() ?? string.Empty,
            PrescribedByDoctorId = doctorId
        };
        return AddAppointment(recordId, doctorId, appointment);
    }

    public MedicalRecord CreatePreventiveAppointment(Guid recordId, Guid doctorId, string procedureName, string description)
    {
        var appointment = new PreventiveAppointment
        {
            ProcedureName = procedureName?.Trim() ?? string.Empty,
            Description = description?.Trim() ?? string.Empty,
            PrescribedByDoctorId = doctorId
        };
        return AddAppointment(recordId, doctorId, appointment);
    }

    public MedicalRecord CompleteAppointment(Guid recordId, Guid appointmentId, Guid employeeId, string executionNotes)
    {
        var record = GetActiveRecordOrThrow(recordId);
        var appointment = record.GetAppointment(appointmentId);
        if (appointment.IsCompleted) throw new InvalidOperationException("Назначение уже выполнено.");

        if (appointment is MedicationAppointment)
        {
            var nurse = _repository.GetNurse(employeeId)
                ?? throw new InvalidOperationException("Медикаментозное назначение должна выполнять медсестра.");
            if (nurse.DepartmentId != record.DepartmentId)
                throw new InvalidOperationException("Медсестра должна работать в отделении пациента.");
        }
        else
        {
            var doctor = _repository.GetDoctor(employeeId)
                ?? throw new InvalidOperationException("Диагностические и профилактические назначения выполняет врач.");
            if (doctor.Id != record.AttendingDoctorId)
                throw new InvalidOperationException("Назначение должен выполнить лечащий врач пациента.");
        }

        appointment.MarkCompleted(employeeId, DateTime.Now, executionNotes);
        _repository.SaveMedicalRecord(record);
        return record;
    }

    public Epicrisis DischargePatient(Guid recordId, Guid doctorId)
    {
        var record = GetActiveRecordOrThrow(recordId);
        if (record.AttendingDoctorId != doctorId)
            throw new InvalidOperationException("Выписку оформляет лечащий врач пациента.");
        var pendingCount = record.Appointments.Count(a => !a.IsCompleted);
        if (pendingCount > 0)
            throw new InvalidOperationException($"Нельзя выписать пациента: осталось невыполненных назначений — {pendingCount}.");

        var patient = _repository.GetPatient(record.PatientId)
            ?? throw new InvalidOperationException("Пациент из ЭМК не найден.");
        var department = _repository.GetDepartment(record.DepartmentId)
            ?? throw new InvalidOperationException("Отделение из ЭМК не найдено.");
        var admittingDoctor = _repository.GetDoctor(record.AdmittingDoctorId)
            ?? throw new InvalidOperationException("Дежурный врач из ЭМК не найден.");
        var attendingDoctor = _repository.GetDoctor(record.AttendingDoctorId)
            ?? throw new InvalidOperationException("Лечащий врач из ЭМК не найден.");

        record.DischargeDate = DateTime.Now;
        _repository.SaveMedicalRecord(record);

        var summaries = record.Appointments
            .Where(a => a.IsCompleted)
            .Select(a => new AppointmentSummary(
                GetAppointmentType(a),
                GetAppointmentName(a),
                a.Description,
                a.CreatedAt,
                GetEmployeeName(a.PerformedByEmployeeId),
                a.PerformedAt,
                a.ExecutionNotes))
            .ToArray();

        return new Epicrisis
        {
            PatientFullName = patient.FullName,
            PatientDateOfBirth = patient.DateOfBirth,
            PatientPhone = patient.PhoneNumber,
            PatientAddress = patient.Address,
            AdmissionDate = record.AdmissionDate,
            DischargeDate = record.DischargeDate.Value,
            InitialDiagnosis = record.InitialDiagnosis,
            DepartmentName = department.Name,
            AdmittingDoctorName = admittingDoctor.FullName,
            AttendingDoctorName = attendingDoctor.FullName,
            CompletedAppointments = summaries
        };
    }

    public string FormatEpicrisis(Epicrisis epicrisis)
    {
        ArgumentNullException.ThrowIfNull(epicrisis);
        var result = new StringBuilder();
        result.AppendLine("ВЫПИСНОЙ ЭПИКРИЗ");
        result.AppendLine(new string('=', 60));
        result.AppendLine($"Пациент: {epicrisis.PatientFullName}");
        result.AppendLine($"Дата рождения: {epicrisis.PatientDateOfBirth:dd.MM.yyyy}");
        result.AppendLine($"Телефон: {DisplayOrDash(epicrisis.PatientPhone)}");
        result.AppendLine($"Адрес: {DisplayOrDash(epicrisis.PatientAddress)}");
        result.AppendLine($"Отделение: {epicrisis.DepartmentName}");
        result.AppendLine($"Период пребывания: {epicrisis.AdmissionDate:dd.MM.yyyy HH:mm} — {epicrisis.DischargeDate:dd.MM.yyyy HH:mm}");
        result.AppendLine($"Диагноз при поступлении: {epicrisis.InitialDiagnosis}");
        result.AppendLine($"Дежурный врач: {epicrisis.AdmittingDoctorName}");
        result.AppendLine($"Лечащий врач: {epicrisis.AttendingDoctorName}");
        result.AppendLine();
        result.AppendLine("ВЫПОЛНЕННЫЕ НАЗНАЧЕНИЯ:");
        if (epicrisis.CompletedAppointments.Count == 0)
        {
            result.AppendLine("Назначения отсутствуют.");
        }
        else
        {
            for (var index = 0; index < epicrisis.CompletedAppointments.Count; index++)
            {
                var item = epicrisis.CompletedAppointments[index];
                result.AppendLine($"{index + 1}. [{item.Type}] {item.Name}");
                result.AppendLine($"   Назначено: {item.CreatedAt:dd.MM.yyyy HH:mm}; выполнено: {item.PerformedAt:dd.MM.yyyy HH:mm}");
                result.AppendLine($"   Описание: {DisplayOrDash(item.Description)}");
                result.AppendLine($"   Выполнил(а): {item.PerformedBy}");
                result.AppendLine($"   Отметка о выполнении: {DisplayOrDash(item.ExecutionNotes)}");
            }
        }
        return result.ToString();
    }

    /// <summary>Adds sample departments and personnel to a new data file so the GUI is immediately usable.</summary>
    public void EnsureDemoData()
    {
        var departments = _repository.GetDepartments().ToDictionary(d => d.Name, StringComparer.OrdinalIgnoreCase);
        var cardiology = EnsureDepartment(departments, "Кардиология", "Кардиологическое отделение.");
        var surgery = EnsureDepartment(departments, "Хирургия", "Хирургическое отделение.");
        var neurology = EnsureDepartment(departments, "Неврология", "Неврологическое отделение.");

        var doctors = _repository.GetDoctors();
        if (!doctors.Any())
        {
            _repository.SaveDoctor(new Doctor { FullName = "Иванов Сергей Петрович", DateOfBirth = new DateTime(1978, 4, 12), PhoneNumber = "+375 29 111-11-11", DepartmentId = cardiology.Id, JobTitle = "Дежурный врач", Specialty = "Терапевт", IsOnDuty = true });
            _repository.SaveDoctor(new Doctor { FullName = "Петрова Анна Викторовна", DateOfBirth = new DateTime(1982, 8, 3), PhoneNumber = "+375 29 222-22-22", DepartmentId = cardiology.Id, JobTitle = "Врач-кардиолог", Specialty = "Кардиолог", IsOnDuty = false });
            _repository.SaveDoctor(new Doctor { FullName = "Сидоров Павел Андреевич", DateOfBirth = new DateTime(1980, 2, 18), PhoneNumber = "+375 29 333-33-33", DepartmentId = surgery.Id, JobTitle = "Врач-хирург", Specialty = "Хирург", IsOnDuty = false });
            _repository.SaveDoctor(new Doctor { FullName = "Козлова Мария Игоревна", DateOfBirth = new DateTime(1985, 11, 9), PhoneNumber = "+375 29 444-44-44", DepartmentId = neurology.Id, JobTitle = "Врач-невролог", Specialty = "Невролог", IsOnDuty = false });
        }

        if (!_repository.GetNurses().Any())
        {
            _repository.SaveNurse(new Nurse { FullName = "Смирнова Елена Олеговна", DateOfBirth = new DateTime(1988, 5, 2), PhoneNumber = "+375 29 555-55-55", DepartmentId = cardiology.Id, JobTitle = "Медсестра" });
            _repository.SaveNurse(new Nurse { FullName = "Волкова Ирина Сергеевна", DateOfBirth = new DateTime(1990, 7, 16), PhoneNumber = "+375 29 666-66-66", DepartmentId = surgery.Id, JobTitle = "Медсестра" });
            _repository.SaveNurse(new Nurse { FullName = "Морозова Ольга Николаевна", DateOfBirth = new DateTime(1987, 12, 21), PhoneNumber = "+375 29 777-77-77", DepartmentId = neurology.Id, JobTitle = "Медсестра" });
        }
    }

    private MedicalRecord AddAppointment(Guid recordId, Guid doctorId, Appointment appointment)
    {
        var record = GetActiveRecordOrThrow(recordId);
        if (record.AttendingDoctorId != doctorId)
            throw new InvalidOperationException("Назначения создает лечащий врач пациента.");
        if (_repository.GetDoctor(doctorId) is null)
            throw new InvalidOperationException("Врач не найден.");
        appointment.EnsureValid();
        record.AddAppointment(appointment);
        _repository.SaveMedicalRecord(record);
        return record;
    }

    private MedicalRecord GetActiveRecordOrThrow(Guid recordId)
    {
        var record = _repository.GetMedicalRecord(recordId)
            ?? throw new InvalidOperationException("ЭМК не найдена.");
        if (!record.IsActive) throw new InvalidOperationException("ЭМК уже закрыта.");
        return record;
    }

    private Department EnsureDepartment(Dictionary<string, Department> departments, string name, string description)
    {
        if (departments.TryGetValue(name, out var existing)) return existing;
        var department = new Department { Name = name, Description = description };
        _repository.SaveDepartment(department);
        departments.Add(name, department);
        return department;
    }

    private string GetEmployeeName(Guid? employeeId)
    {
        if (!employeeId.HasValue) return "Не указан";
        return _repository.GetNurse(employeeId.Value)?.FullName
            ?? _repository.GetDoctor(employeeId.Value)?.FullName
            ?? "Неизвестный сотрудник";
    }

    private static string GetAppointmentType(Appointment appointment) => appointment switch
    {
        MedicationAppointment => "Медикаментозное",
        DiagnosticAppointment => "Диагностическое",
        PreventiveAppointment => "Профилактическое",
        _ => "Другое"
    };

    private static string GetAppointmentName(Appointment appointment) => appointment switch
    {
        MedicationAppointment medication => medication.Form == MedicationForm.Injection
            ? $"Инъекция: {medication.MedicationName}, количество: {medication.InjectionCount}"
            : $"Таблетки: {medication.MedicationName}, дозировка: {medication.Dosage}, дней: {medication.DurationDays}",
        DiagnosticAppointment diagnostic => diagnostic.ExaminationName,
        PreventiveAppointment preventive => preventive.ProcedureName,
        _ => appointment.GetType().Name
    };

    private static string DisplayOrDash(string? value) => string.IsNullOrWhiteSpace(value) ? "—" : value;
}
