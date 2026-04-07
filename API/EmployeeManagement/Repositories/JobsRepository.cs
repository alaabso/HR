using Data.Models.Entities;
using EmployeeManagement.Data;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class JobsRepository : IJob
    {
        private readonly HRDbContext hRDbContext;

        public JobsRepository(HRDbContext hRDbContext)
        {
            this.hRDbContext = hRDbContext;
        }
        public async Task<Job> AddJob(Job job)
        {
            var result = await this.hRDbContext.jobs.AddAsync(job);

            await this.hRDbContext.SaveChangesAsync();

            return result.Entity;
        }

        

        public async Task<Job> DeleteJob(int id)
        {
            var result = await this.hRDbContext.jobs.FindAsync(id);

            if (result == null)
            {
                return null;
            }
            else
            {

                this.hRDbContext.jobs.Remove(result);

                await this.hRDbContext.SaveChangesAsync();

                return result;
            }
        }

        public async Task<Job> FindJob(int id)
        {
            var job = await this.hRDbContext.jobs.SingleOrDefaultAsync(c => c.Id== id);
            return job;
        }

        public async Task<IEnumerable<Titles>> GetTitles()
        {
            var titles = await this.hRDbContext.titles.ToListAsync();

            return titles;
        }

        public async Task<IEnumerable<Job>> Jobs()
        {
            var jobs = await this.hRDbContext.jobs.ToListAsync();

            return jobs;
        }

        public async Task<Job> UpdateJob(Job job)
        {
            var result = await this.hRDbContext.jobs.FindAsync(job.Id);

            if (result == null)
            {
                return null;
            }
            else
            {
                result.titleid = job.titleid;
                result.job = job.job;
                result.Description = job.Description;
                result.Maximumposition = job.Maximumposition;
                result.FTE = job.FTE;
               
                this.hRDbContext.jobs.Update(result);

                await this.hRDbContext.SaveChangesAsync();

                return result;
            }
        }
    }
}
