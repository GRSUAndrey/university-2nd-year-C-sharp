using Lab6.Domain.Entities;
using Lab6.Domain.Repositories;

namespace Lab6.Services;

/// <summary>Repository pattern: provides one application-facing abstraction over the DAO objects.</summary>
public sealed class HospitalRepository : IHospitalRepository
{
    private readonly IPatientDao _patients;
    private readonly IDepartmentDao _departments;
    private readonly IEmployeeDao _employees;
    private readonly IMedicalRecordDao _medicalRecords;

    public HospitalRepository(IPatientDao patients, IDepartmentDao departments, IEmployeeDao employees, IMedicalRecordDao medicalRecords)
    {
        _patients = patients ?? throw new ArgumentNullException(nameof(patients));
        _departments = departments ?? throw new ArgumentNullException(nameof(departments));
        _employees = employees ?? throw new ArgumentNullException(nameof(employees));
        _medicalRecords = medicalRecords ?? throw new ArgumentNullException(nameof(medicalRecords));
    }

    public IReadOnlyList<Patient> GetPatients() => _patients.GetAll();
    public Patient? GetPatient(Guid id) => _patients.GetById(id);
    public void SavePatient(Patient patient) => _patients.Save(patient);

    public IReadOnlyList<Department> GetDepartments() => _departments.GetAll();
    public Department? GetDepartment(Guid id) => _departments.GetById(id);
    public void SaveDepartment(Department department) => _departments.Save(department);

    public IReadOnlyList<Doctor> GetDoctors() => _employees.GetDoctors();
    public Doctor? GetDoctor(Guid id) => _employees.GetDoctorById(id);
    public void SaveDoctor(Doctor doctor) => _employees.SaveDoctor(doctor);
    public IReadOnlyList<Nurse> GetNurses() => _employees.GetNurses();
    public Nurse? GetNurse(Guid id) => _employees.GetNurseById(id);
    public void SaveNurse(Nurse nurse) => _employees.SaveNurse(nurse);

    public IReadOnlyList<MedicalRecord> GetMedicalRecords() => _medicalRecords.GetAll();
    public MedicalRecord? GetMedicalRecord(Guid id) => _medicalRecords.GetById(id);
    public MedicalRecord? GetActiveMedicalRecordByPatient(Guid patientId) => _medicalRecords.GetActiveByPatientId(patientId);
    public void SaveMedicalRecord(MedicalRecord medicalRecord) => _medicalRecords.Save(medicalRecord);
}
