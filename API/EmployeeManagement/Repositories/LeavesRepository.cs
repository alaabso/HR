using Data.Models.Entities;
using EmployeeManagement.Data;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class LeavesRepository : ILeaveRepository
    {
        private readonly HRDbContext hRDbContext;

        public LeavesRepository(HRDbContext hRDbContext)
        {
            this.hRDbContext = hRDbContext;
        }

        public async Task<Leave> AddLeave(Leave leave)
        {
            var result = await this.hRDbContext.leaves.AddAsync(leave);

            await this.hRDbContext.SaveChangesAsync();

            return result.Entity;
        }

        public async Task<Leave> DeleteLeave(int Id)
        {
            var result = await this.hRDbContext.leaves.FindAsync(Id);

            if (result == null)
            {
                return null;
            }
            else
            {

                this.hRDbContext.leaves.Remove(result);

                await this.hRDbContext.SaveChangesAsync();

                return result;
            }
        }

        public async Task<Leave> FindLeave(int Id)
        {
            var leave = await this.hRDbContext.leaves.SingleOrDefaultAsync(c => c.Id == Id);
            return leave;
        }

        public async Task<IEnumerable<Employee>> GetEmployees()
        {
            var employees = await this.hRDbContext.employees.ToListAsync();

            return employees;
        }

        public async Task<IEnumerable<Leave>> Leaves()
        {
            var leaves = await this.hRDbContext.leaves.ToListAsync();

            return leaves;
        }

        public async Task<Leave> UpdateLeave(Leave leave)
        {
            var result = await this.hRDbContext.leaves.FindAsync(leave.Id);

            if (result == null)
            {
                return null;
            }
            else
            {
                result.EmployeeId = leave.EmployeeId;
                result.LeaveType = leave.LeaveType;
                result.Days = leave.Days;
                result.Comment = leave.Comment;
                result.StartDate = leave.StartDate;
                result.EndDate = leave.EndDate;
                result.Status = leave.Status;
                result.CreatedDate = leave.CreatedDate;
                result.CreatedBy = leave.CreatedBy;
                result.ModifiedBy = leave.ModifiedBy;
                result.ModifiedDate = leave.ModifiedDate;

                this.hRDbContext.leaves.Update(result);

                await this.hRDbContext.SaveChangesAsync();

                return result;
            }
        }
    }
}
