using Xunit;
using Lab6.DataAccess;
using Lab6.Domain.Entities;
using Lab6.Domain.Enums;
using Lab6.Domain.Rules;
using Lab6.Services;

namespace Lab6.Tests;

public sealed class HospitalServiceTests
{
    [Fact]
    public void PatientValidation_ReportsRequiredFieldsAndFutureBirthDate()
    {
        var patient = new Patient
        {
            FullName = " ",
            DateOfBirth = DateTime.Today.AddDays(1),
            Address = ""
        };

        var errors = patient.Validate();

        Assert.Contains(errors, error => error.Contains("ФИО"));
        Assert.Contains(errors, error => error.Contains("будущем"));
        Assert.Contains(errors, error => error.Contains("Адрес"));
    }

    [Fact]
    public void AdmitPatient_RequiresOnDutyAdmittingDoctor()
    {
        using var context = new TestContext();
        var patient = TestContext.CreatePatient();

        var exception = Assert.Throws<InvalidOperationException>(() => context.Service.AdmitPatient(
            patient, context.Department.Id, context.OffDutyDoctor.Id, context.AttendingDoctor.Id, "ОРВИ"));

        Assert.Contains("дежурный врач", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(context.Service.GetMedicalRecords());
    }

    [Fact]
    public void AdmitPatient_CreatesElectronicMedicalRecordAndStoresPatient()
    {
        using var context = new TestContext();
        var patient = TestContext.CreatePatient();

        var record = context.Admit(patient);

        Assert.True(record.IsActive);
        Assert.Equal(patient.Id, record.PatientId);
        Assert.Equal(context.Department.Id, record.DepartmentId);
        Assert.Equal(context.AttendingDoctor.Id, record.AttendingDoctorId);
        Assert.Equal("Пневмония", record.InitialDiagnosis);
        Assert.NotNull(context.Service.GetPatient(patient.Id));
    }

    [Fact]
    public void CreateAppointment_OnlyAttendingDoctorCanPrescribe()
    {
        using var context = new TestContext();
        var record = context.Admit(TestContext.CreatePatient());

        var exception = Assert.Throws<InvalidOperationException>(() => context.Service.CreateDiagnosticAppointment(
            record.Id, context.OffDutyDoctor.Id, "Анализ крови", "Общий анализ"));

        Assert.Contains("лечащий врач", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void MedicationAppointment_CanBeCompletedByNurseButNotDoctor()
    {
        using var context = new TestContext();
        var record = context.Admit(TestContext.CreatePatient());
        var updated = context.Service.CreateMedicationAppointment(record.Id, context.AttendingDoctor.Id,
            MedicationForm.Injection, "Цефтриаксон", "Внутримышечно", injectionCount: 3);
        var appointment = Assert.IsType<MedicationAppointment>(Assert.Single(updated.Appointments));

        Assert.Throws<InvalidOperationException>(() => context.Service.CompleteAppointment(
            record.Id, appointment.Id, context.AttendingDoctor.Id, "Выполнено"));

        var completed = context.Service.CompleteAppointment(record.Id, appointment.Id, context.Nurse.Id, "Выполнено без осложнений");
        var completedAppointment = Assert.Single(completed.Appointments);
        Assert.True(completedAppointment.IsCompleted);
        Assert.Equal((Guid?)context.Nurse.Id, completedAppointment.PerformedByEmployeeId);
    }

    [Fact]
    public void DiagnosticAppointment_CanBeCompletedByAttendingDoctorButNotNurse()
    {
        using var context = new TestContext();
        var record = context.Admit(TestContext.CreatePatient());
        var updated = context.Service.CreateDiagnosticAppointment(record.Id, context.AttendingDoctor.Id, "УЗИ", "УЗИ брюшной полости");
        var appointment = Assert.Single(updated.Appointments);

        Assert.Throws<InvalidOperationException>(() => context.Service.CompleteAppointment(
            record.Id, appointment.Id, context.Nurse.Id, "Готово"));

        var completed = context.Service.CompleteAppointment(record.Id, appointment.Id, context.AttendingDoctor.Id, "Заключение внесено");
        Assert.True(Assert.Single(completed.Appointments).IsCompleted);
    }

    [Fact]
    public void TabletAppointment_RequiresDosageAndDuration()
    {
        var appointment = new MedicationAppointment
        {
            Form = MedicationForm.Tablets,
            MedicationName = "Препарат",
            PrescribedByDoctorId = Guid.NewGuid(),
            Description = "Приём внутрь",
            Dosage = "",
            DurationDays = 0
        };

        var errors = appointment.Validate();

        Assert.Contains(errors, error => error.Contains("дозировку"));
        Assert.Contains(errors, error => error.Contains("количество дней"));
    }

    [Fact]
    public void Discharge_IsBlockedUntilAllAppointmentsAreCompleted()
    {
        using var context = new TestContext();
        var record = context.Admit(TestContext.CreatePatient());
        var updated = context.Service.CreatePreventiveAppointment(record.Id, context.AttendingDoctor.Id, "ЛФК", "Ежедневно");
        var appointment = Assert.Single(updated.Appointments);

        var exception = Assert.Throws<InvalidOperationException>(() => context.Service.DischargePatient(record.Id, context.AttendingDoctor.Id));

        Assert.Contains("невыполненных назначений", exception.Message);
        Assert.True(context.Service.GetMedicalRecord(record.Id)!.IsActive);
        context.Service.CompleteAppointment(record.Id, appointment.Id, context.AttendingDoctor.Id, "Выполнено");
        var epicrisis = context.Service.DischargePatient(record.Id, context.AttendingDoctor.Id);
        Assert.Single(epicrisis.CompletedAppointments);
        Assert.False(context.Service.GetMedicalRecord(record.Id)!.IsActive);
    }

    [Fact]
    public void JsonStorage_PreservesDerivedAppointmentTypes()
    {
        using var context = new TestContext();
        var record = context.Admit(TestContext.CreatePatient());
        context.Service.CreateMedicationAppointment(record.Id, context.AttendingDoctor.Id,
            MedicationForm.Tablets, "Витамин", "После еды", dosage: "1 таблетка", durationDays: 7);

        var reopenedDatabase = new JsonHospitalDatabase(context.Database.FilePath);
        var loaded = reopenedDatabase.MedicalRecords.GetById(record.Id)!;

        var medication = Assert.IsType<MedicationAppointment>(Assert.Single(loaded.Appointments));
        Assert.Equal("Витамин", medication.MedicationName);
        Assert.Equal(MedicationForm.Tablets, medication.Form);
        Assert.Equal("1 таблетка", medication.Dosage);
        Assert.Equal(7, medication.DurationDays);
    }

    [Fact]
    public void Epicrisis_ContainsPatientStayDiagnosisAndCompletedAppointments()
    {
        using var context = new TestContext();
        var record = context.Admit(TestContext.CreatePatient());
        var withAppointment = context.Service.CreateMedicationAppointment(record.Id, context.AttendingDoctor.Id,
            MedicationForm.Injection, "Антибиотик", "Инъекция", injectionCount: 2);
        var appointment = Assert.Single(withAppointment.Appointments);
        context.Service.CompleteAppointment(record.Id, appointment.Id, context.Nurse.Id, "Курс завершён");

        var epicrisis = context.Service.DischargePatient(record.Id, context.AttendingDoctor.Id);
        var text = context.Service.FormatEpicrisis(epicrisis);

        Assert.Equal("Иванов Иван Иванович", epicrisis.PatientFullName);
        Assert.Equal("Пневмония", epicrisis.InitialDiagnosis);
        Assert.Contains("ВЫПИСНОЙ ЭПИКРИЗ", text);
        Assert.Contains("Антибиотик", text);
        Assert.Contains("Курс завершён", text);
    }

    private sealed class TestContext : IDisposable
    {
        private readonly string _directory = Path.Combine(Path.GetTempPath(), "Lab6.Tests", Guid.NewGuid().ToString("N"));

        public TestContext()
        {
            Directory.CreateDirectory(_directory);
            Database = new JsonHospitalDatabase(Path.Combine(_directory, "hospital.json"));
            Service = new HospitalService(new HospitalRepository(Database.Patients, Database.Departments, Database.Employees, Database.MedicalRecords));
            Department = new Department { Name = "Терапия", Description = "Тестовое отделение" };
            Database.Departments.Save(Department);
            AttendingDoctor = new Doctor
            {
                FullName = "Лечащий Врач",
                DateOfBirth = new DateTime(1980, 1, 1),
                PhoneNumber = "123",
                DepartmentId = Department.Id,
                JobTitle = "Врач-терапевт",
                Specialty = "Терапия",
                IsOnDuty = false
            };
            OffDutyDoctor = new Doctor
            {
                FullName = "Врач Не Дежурный",
                DateOfBirth = new DateTime(1981, 1, 1),
                PhoneNumber = "456",
                DepartmentId = Department.Id,
                JobTitle = "Врач",
                Specialty = "Терапия",
                IsOnDuty = false
            };
            var dutyDoctor = new Doctor
            {
                FullName = "Дежурный Врач",
                DateOfBirth = new DateTime(1979, 1, 1),
                PhoneNumber = "789",
                DepartmentId = Department.Id,
                JobTitle = "Дежурный врач",
                Specialty = "Терапия",
                IsOnDuty = true
            };
            Nurse = new Nurse
            {
                FullName = "Тестовая Медсестра",
                DateOfBirth = new DateTime(1985, 1, 1),
                PhoneNumber = "555",
                DepartmentId = Department.Id,
                JobTitle = "Медсестра"
            };
            Database.Employees.SaveDoctor(AttendingDoctor);
            Database.Employees.SaveDoctor(OffDutyDoctor);
            Database.Employees.SaveDoctor(dutyDoctor);
            Database.Employees.SaveNurse(Nurse);
            DutyDoctor = dutyDoctor;
        }

        public JsonHospitalDatabase Database { get; }
        public HospitalService Service { get; }
        public Department Department { get; }
        public Doctor AttendingDoctor { get; }
        public Doctor OffDutyDoctor { get; }
        public Doctor DutyDoctor { get; }
        public Nurse Nurse { get; }

        public MedicalRecord Admit(Patient patient) => Service.AdmitPatient(
            patient, Department.Id, DutyDoctor.Id, AttendingDoctor.Id, "Пневмония");

        public static Patient CreatePatient() => new()
        {
            FullName = "Иванов Иван Иванович",
            DateOfBirth = new DateTime(1995, 6, 15),
            PhoneNumber = "+375 29 123-45-67",
            Address = "г. Гродно, ул. Тестовая, 1"
        };

        public void Dispose()
        {
            try { if (Directory.Exists(_directory)) Directory.Delete(_directory, true); }
            catch (IOException) { }
        }
    }
}
