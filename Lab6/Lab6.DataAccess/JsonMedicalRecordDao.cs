using Lab6.Domain.Entities;
using Lab6.Domain.Repositories;

namespace Lab6.DataAccess;

internal sealed class JsonMedicalRecordDao(JsonFileStorage storage) : IMedicalRecordDao
{
    public IReadOnlyList<MedicalRecord> GetAll() => storage.Read(data => data.MedicalRecords.OrderByDescending(r => r.AdmissionDate).ToList());
    public MedicalRecord? GetById(Guid id) => storage.Read(data => data.MedicalRecords.FirstOrDefault(r => r.Id == id));
    public MedicalRecord? GetActiveByPatientId(Guid patientId) => storage.Read(data => data.MedicalRecords.FirstOrDefault(r => r.PatientId == patientId && r.IsActive));

    public void Save(MedicalRecord medicalRecord)
    {
        ArgumentNullException.ThrowIfNull(medicalRecord);
        medicalRecord.EnsureValid();
        foreach (var appointment in medicalRecord.Appointments) appointment.EnsureValid();
        storage.Write(data =>
        {
            var index = data.MedicalRecords.FindIndex(item => item.Id == medicalRecord.Id);
            if (index >= 0) data.MedicalRecords[index] = medicalRecord; else data.MedicalRecords.Add(medicalRecord);
        });
    }
}
