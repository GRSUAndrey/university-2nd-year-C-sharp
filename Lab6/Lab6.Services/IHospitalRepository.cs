using Lab6.Domain.Entities;

namespace Lab6.Services;

/// <summary>Repository contract used by the application facade.</summary>
public interface IHospitalRepository
{
    IReadOnlyList<Patient> GetPatients();
    Patient? GetPatient(Guid id);
    void SavePatient(Patient patient);

    IReadOnlyList<Department> GetDepartments();
    Department? GetDepartment(Guid id);
    void SaveDepartment(Department department);

    IReadOnlyList<Doctor> GetDoctors();
    Doctor? GetDoctor(Guid id);
    void SaveDoctor(Doctor doctor);
    IReadOnlyList<Nurse> GetNurses();
    Nurse? GetNurse(Guid id);
    void SaveNurse(Nurse nurse);

    IReadOnlyList<MedicalRecord> GetMedicalRecords();
    MedicalRecord? GetMedicalRecord(Guid id);
    MedicalRecord? GetActiveMedicalRecordByPatient(Guid patientId);
    void SaveMedicalRecord(MedicalRecord medicalRecord);
}
