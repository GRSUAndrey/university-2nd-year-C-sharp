using Lab6.Domain.Entities;
using Lab6.Domain.Repositories;

namespace Lab6.DataAccess;

internal sealed class JsonDepartmentDao(JsonFileStorage storage) : IDepartmentDao
{
    public IReadOnlyList<Department> GetAll() => storage.Read(data => data.Departments.OrderBy(d => d.Name).ToList());
    public Department? GetById(Guid id) => storage.Read(data => data.Departments.FirstOrDefault(d => d.Id == id));

    public void Save(Department department)
    {
        ArgumentNullException.ThrowIfNull(department);
        department.EnsureValid();
        storage.Write(data =>
        {
            var index = data.Departments.FindIndex(item => item.Id == department.Id);
            if (index >= 0) data.Departments[index] = department; else data.Departments.Add(department);
        });
    }
}
