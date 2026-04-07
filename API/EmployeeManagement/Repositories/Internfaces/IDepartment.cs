using Data.Models.Entities;

namespace EmployeeManagement.Repositories.Internfaces
{
    public interface IDepartment
    {
        Task<IEnumerable<Departments>> departments();

        Task<Departments> AddDepartment(Departments department);

        Task<Departments> FindDepartment(string name);

        Task<Departments> UpdateDepartment(Departments department);

        Task<Departments> DeleteDepartment(int id);

    }
}
