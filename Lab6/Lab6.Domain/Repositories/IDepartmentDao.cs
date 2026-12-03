using Lab6.Domain.Entities;

namespace Lab6.Domain.Repositories;

public interface IDepartmentDao
{
    IReadOnlyList<Department> GetAll();
    Department? GetById(Guid id);
    void Save(Department department);
}
