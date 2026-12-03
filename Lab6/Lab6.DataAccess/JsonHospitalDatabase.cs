using Lab6.Domain.Repositories;

namespace Lab6.DataAccess;

/// <summary>Composition root for JSON-backed DAO implementations. All DAOs share one storage file.</summary>
public sealed class JsonHospitalDatabase
{
    public JsonHospitalDatabase(string? filePath = null)
    {
        var storage = new JsonFileStorage(filePath ?? GetDefaultFilePath());
        FilePath = storage.FilePath;
        Patients = new JsonPatientDao(storage);
        Departments = new JsonDepartmentDao(storage);
        Employees = new JsonEmployeeDao(storage);
        MedicalRecords = new JsonMedicalRecordDao(storage);
    }

    public string FilePath { get; }
    public IPatientDao Patients { get; }
    public IDepartmentDao Departments { get; }
    public IEmployeeDao Employees { get; }
    public IMedicalRecordDao MedicalRecords { get; }

    private static string GetDefaultFilePath()
    {
        var directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Lab6",
            "Data");
        return Path.Combine(directory, "hospital-data.json");
    }
}
