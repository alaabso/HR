using Data.Models.Entities;
using EmployeeManagement.Data;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class TitlesRepository : ITitles
    {
        private readonly HRDbContext hRDbContext;

        public TitlesRepository(HRDbContext hRDbContext)
        {
            this.hRDbContext = hRDbContext;
        }
        

        public async Task<Titles> Addtitle(Titles title)
        {
            var result = await this.hRDbContext.titles.AddAsync(title);

            await this.hRDbContext.SaveChangesAsync();

            return result.Entity;
        }

       
        public async Task<Titles> DeleteTitle(int id)
        {
            var result = await this.hRDbContext.titles.FindAsync(id);

            if (result == null)
            {
                return null;
            }
            else
            {

                this.hRDbContext.titles.Remove(result);

                await this.hRDbContext.SaveChangesAsync();

                return result;
            }
        }

        public async Task<Titles> FindTitle(int id)
        {
            var title = await this.hRDbContext.titles.SingleOrDefaultAsync(c => c.id == id);
            return title;
        }

        public async Task<IEnumerable<Titles>> Titles()
        {
            var titles = await this.hRDbContext.titles.ToListAsync();

            return titles;
        }

        public async Task<Titles> UpdateTitle(Titles title)
        {
            var result = await this.hRDbContext.titles.FindAsync(title.id);

            if (result == null)
            {
                return null;
            }
            else
            {
                result.title = title.title;
                this.hRDbContext.titles.Update(result);

                await this.hRDbContext.SaveChangesAsync();

                return result;
            }
        }
    }
}
