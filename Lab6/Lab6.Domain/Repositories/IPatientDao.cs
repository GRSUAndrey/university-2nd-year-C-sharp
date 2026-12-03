using Lab6.Domain.Entities;

namespace Lab6.Domain.Repositories;

public interface IPatientDao
{
    IReadOnlyList<Patient> GetAll();
    Patient? GetById(Guid id);
    void Save(Patient patient);
}
