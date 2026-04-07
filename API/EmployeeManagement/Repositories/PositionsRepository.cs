using Data.Models.Entities;
using EmployeeManagement.Data;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class PositionsRepository : IPosition
    {
        private readonly HRDbContext hRDbContext;

        public PositionsRepository(HRDbContext hRDbContext)
        {
            this.hRDbContext = hRDbContext;
        }
        public async Task<Position> AddPossition(Position position)
        {
            var result = await this.hRDbContext.position.AddAsync(position);

            await this.hRDbContext.SaveChangesAsync();

            return result.Entity;
        }

        
        public async Task<Position> DeletePosition(int id)
        {
            var result = await this.hRDbContext.position.FindAsync(id);

            if (result == null)
            {
                return null;
            }
            else
            {

                this.hRDbContext.position.Remove(result);

                await this.hRDbContext.SaveChangesAsync();

                return result;
            }
        }

        public async Task<Position> FindPosition(int id)
        {
            var position = await this.hRDbContext.position.SingleOrDefaultAsync(c => c.Id == id);
            return position;
        }

        public async Task<IEnumerable<Job>> GetJobs()
        {
            var jobs = await this.hRDbContext.jobs.ToListAsync();

            return jobs;
        }

        public async Task<IEnumerable<Position>> Positions()
        {
            var titles = await this.hRDbContext.position.Where(p=>p.isFilled == false).ToListAsync();

            return titles;
        }

        public async Task<Position> UpdatePosition(Position position)
        {
            var result = await this.hRDbContext.position.FindAsync(position.Id);

            if (result == null)
            {
                return null;
            }
            else
            {
                result.jobid = position.jobid;
                result.DepartmentId = position.DepartmentId;
                result.ActivationDate = position.ActivationDate;
                result.Retirement   = position.Retirement;
                result.IsInternship     = position.IsInternship;
                result.ReportsToPossion = position.ReportsToPossion;
                
                this.hRDbContext.position.Update(result);

                await this.hRDbContext.SaveChangesAsync();

                return result;
            }
        }
    }
}
