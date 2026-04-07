using Data.Models.Entities;

namespace EmployeeManagement.Repositories.Internfaces
{
    public interface IEmployee
    {
        Task<IEnumerable<Employee>> employees();

        Task<Employee> AddEmployee(Employee employee);

        Task<Employee> FindEmployee(int id);

        Task<Employee> UpdateEmployee(Employee employee);

        Task<Employee> DeleteEmployee(int id);
    }
}
