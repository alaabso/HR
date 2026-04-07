using Data.Models.Entities;
using EmployeeManagement.Data;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class LeaveSummaryRepository : ILeaveSummaryRepository
    {
        private readonly HRDbContext hRDbContext;
        public LeaveSummaryRepository(HRDbContext hRDbContext)
        {
            this.hRDbContext = hRDbContext;
        }
        public async Task<Employee> GetEmployeeById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Employee>> GetEmployees()
        {
            var employees = await this.hRDbContext.employees.ToListAsync();
            return employees;
            
        }

        public Task<Leave> GetLeaveById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Leave>> GetLeaves()
        {
            var leaves = await this.hRDbContext.leaves.ToListAsync();
            return leaves;
        }

        public Task<Position> GetPositionById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Position>> GetPositions()
        {
            var positions = await this.hRDbContext.position.ToListAsync();
            return positions;
        }

        public Task<StartingLeaveBalance> GetStartingLeaveBalanceById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<StartingLeaveBalance>> GetStartingLeaveBalances()
        {
            var startingLeaveBalances = await this.hRDbContext.startingLeaveBalances.ToListAsync();
            return startingLeaveBalances;
        }
    }
}
