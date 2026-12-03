using Lab6.Domain.Entities;

namespace Lab6.Domain.Repositories;

public interface IEmployeeDao
{
    IReadOnlyList<Doctor> GetDoctors();
    Doctor? GetDoctorById(Guid id);
    void SaveDoctor(Doctor doctor);

    IReadOnlyList<Nurse> GetNurses();
    Nurse? GetNurseById(Guid id);
    void SaveNurse(Nurse nurse);
}
