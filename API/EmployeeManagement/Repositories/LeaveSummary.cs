using Data.Models.Entities;
using EmployeeManagement.Data;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class LeaveSummary : ILeaveSummaryRepository
    {
        private readonly HRDbContext hRDbContext;
        public LeaveSummary(HRDbContext hRDbContext)
        {
            this.hRDbContext = hRDbContext;
        }
        public Task<Employee> GetEmployeeById(int id)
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
            var leave = await this.hRDbContext.leaves.ToListAsync();
            return leave;
        }

        public Task<Position> GetPositionById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Position>> GetPositions()
        {
            var position = await this.hRDbContext.position.ToListAsync();
            return position;
        }

        public Task<StartingLeaveBalance> GetStartingLeaveBalanceById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<StartingLeaveBalance>> GetStartingLeaveBalances()
        {
            throw new NotImplementedException();
        }
    }
}
