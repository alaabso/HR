using Data.Models.Entities;
using EmployeeManagement.Data;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class EmployeeRepository : IEmployee
    {
        private readonly HRDbContext hRDbContext;

        public EmployeeRepository(HRDbContext hRDbContext)
        {
            this.hRDbContext = hRDbContext;
        }
        public async Task<Employee> AddEmployee(Employee employee)
        {
            var result = await this.hRDbContext.employees.AddAsync(employee);

            await this.hRDbContext.SaveChangesAsync();

            return result.Entity;
        }

        public async Task<Employee> DeleteEmployee(int id)
        {
            var result = await this.hRDbContext.employees.FindAsync(id);

            if (result == null)
            {
                return null;
            }
            else
            {

                this.hRDbContext.employees.Remove(result);

                await this.hRDbContext.SaveChangesAsync();

                return result;
            }
        }

        public async Task<IEnumerable<Employee>> employees()
        {
            var departments = await this.hRDbContext.employees.OrderByDescending(e => e.EmployeeId).ToListAsync();

            return departments;
        }

        public async Task<Employee> FindEmployee(int id)
        {
            var dep = await this.hRDbContext.employees.SingleOrDefaultAsync(c => c.EmployeeId == id);
            return dep;
        }

        public async Task<Employee> UpdateEmployee(Employee employee)
        {
            var result = await this.hRDbContext.employees.FindAsync(employee.EmployeeId);

            if (result == null)
            {
                return null;
            }
            else 
            {
               result.FullName = employee.FullName;
                result.PossitionId = employee.PossitionId;
                result.officelocation = employee.officelocation;
                result.HireDate = employee.HireDate;
                result.IsManager = employee.IsManager;
                result.DOB = employee.DOB;
        

                this.hRDbContext.employees.Update(result);

                await this.hRDbContext.SaveChangesAsync();

                return result;
            }
        }
    }
}
