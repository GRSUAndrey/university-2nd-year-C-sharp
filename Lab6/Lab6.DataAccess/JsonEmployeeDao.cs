using Lab6.Domain.Entities;
using Lab6.Domain.Repositories;

namespace Lab6.DataAccess;

internal sealed class JsonEmployeeDao(JsonFileStorage storage) : IEmployeeDao
{
    public IReadOnlyList<Doctor> GetDoctors() => storage.Read(data => data.Doctors.OrderBy(d => d.FullName).ToList());
    public Doctor? GetDoctorById(Guid id) => storage.Read(data => data.Doctors.FirstOrDefault(d => d.Id == id));
    public IReadOnlyList<Nurse> GetNurses() => storage.Read(data => data.Nurses.OrderBy(n => n.FullName).ToList());
    public Nurse? GetNurseById(Guid id) => storage.Read(data => data.Nurses.FirstOrDefault(n => n.Id == id));

    public void SaveDoctor(Doctor doctor)
    {
        ArgumentNullException.ThrowIfNull(doctor);
        doctor.EnsureValid();
        storage.Write(data =>
        {
            var index = data.Doctors.FindIndex(item => item.Id == doctor.Id);
            if (index >= 0) data.Doctors[index] = doctor; else data.Doctors.Add(doctor);
        });
    }

    public void SaveNurse(Nurse nurse)
    {
        ArgumentNullException.ThrowIfNull(nurse);
        nurse.EnsureValid();
        storage.Write(data =>
        {
            var index = data.Nurses.FindIndex(item => item.Id == nurse.Id);
            if (index >= 0) data.Nurses[index] = nurse; else data.Nurses.Add(nurse);
        });
    }
}
