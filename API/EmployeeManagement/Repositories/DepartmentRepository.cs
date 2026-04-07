using Data.Models.Entities;
using EmployeeManagement.Data;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class DepartmentRepository : IDepartment
    {
        private readonly HRDbContext hRDbContext;

        public DepartmentRepository(HRDbContext hRDbContext)
        {
            this.hRDbContext = hRDbContext;
        }

        public async Task<Departments> AddDepartment(Departments department)
        {
            var result = await this.hRDbContext.departments.AddAsync(department);

            await this.hRDbContext.SaveChangesAsync();

            return result.Entity;
        }

       

        public async Task<Departments> DeleteDepartment(int id)
        {
            var result = await this.hRDbContext.departments.FindAsync(id);

            if (result == null)
            {
                return null;
            }
            else
            {

                this.hRDbContext.departments.Remove(result);

                await this.hRDbContext.SaveChangesAsync();

                return result;
            }
        }

        public async Task<IEnumerable<Departments>> departments()
        {
            var departments = await this.hRDbContext.departments.ToListAsync();

            return departments;
        }

       

        public async Task<Departments> FindDepartment(string name)
        {
            var dep = await this.hRDbContext.departments.SingleOrDefaultAsync(c => c.DepName == name);
            return dep;
        }

        public async Task<Departments> UpdateDepartment(Departments department)
        {
            var result = await this.hRDbContext.departments.FindAsync(department.Id);

            if (result == null)
            {
                return null;
            }
            else
            {
                result.DepName = department.DepName;

                this.hRDbContext.departments.Update(result);

                await this.hRDbContext.SaveChangesAsync();

                return result;
            }
        }
    }
}
