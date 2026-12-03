using Lab6.Domain.Entities;
using Lab6.Domain.Repositories;

namespace Lab6.DataAccess;

internal sealed class JsonPatientDao(JsonFileStorage storage) : IPatientDao
{
    public IReadOnlyList<Patient> GetAll() => storage.Read(data => data.Patients.OrderBy(p => p.FullName).ToList());
    public Patient? GetById(Guid id) => storage.Read(data => data.Patients.FirstOrDefault(p => p.Id == id));

    public void Save(Patient patient)
    {
        ArgumentNullException.ThrowIfNull(patient);
        patient.EnsureValid();
        storage.Write(data => Upsert(data.Patients, patient, item => item.Id));
    }

    private static void Upsert<T>(List<T> items, T value, Func<T, Guid> getId)
    {
        var index = items.FindIndex(item => getId(item) == getId(value));
        if (index >= 0) items[index] = value; else items.Add(value);
    }
}
