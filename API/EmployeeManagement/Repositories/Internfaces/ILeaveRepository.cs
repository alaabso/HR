using Data.Models.Entities;

namespace EmployeeManagement.Repositories.Internfaces
{
    public interface ILeaveRepository
    {
        Task<IEnumerable<Leave>> Leaves();
        Task<IEnumerable<Employee>> GetEmployees();

        Task<Leave> AddLeave(Leave leave);

        Task<Leave> FindLeave(int Id);

        Task<Leave> UpdateLeave(Leave leave);

        Task<Leave> DeleteLeave(int Id);
    }
}
