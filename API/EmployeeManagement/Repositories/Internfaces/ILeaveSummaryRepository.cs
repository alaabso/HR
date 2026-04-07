using Data.Models.Entities;

namespace EmployeeManagement.Repositories.Internfaces
{
    public interface ILeaveSummaryRepository
    {
        Task<IEnumerable<Employee>> GetEmployees();
        Task<IEnumerable<Position>> GetPositions();
        Task<IEnumerable<StartingLeaveBalance>> GetStartingLeaveBalances();
        Task<IEnumerable<Leave>> GetLeaves();

        Task<Employee> GetEmployeeById(int id);
        Task<Position> GetPositionById(int id);
        Task<StartingLeaveBalance> GetStartingLeaveBalanceById(int id);
        Task<Leave> GetLeaveById(int id);
    }
}
