using Lab6.Domain.Entities;

namespace Lab6.Domain.Repositories;

public interface IMedicalRecordDao
{
    IReadOnlyList<MedicalRecord> GetAll();
    MedicalRecord? GetById(Guid id);
    MedicalRecord? GetActiveByPatientId(Guid patientId);
    void Save(MedicalRecord medicalRecord);
}
