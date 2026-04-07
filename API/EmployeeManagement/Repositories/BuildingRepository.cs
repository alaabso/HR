using Data.Models.Entities;
using EmployeeManagement.Data;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class BuildingRepository : Ibuilding
    {
        private readonly HRDbContext hRDbContext;

        public BuildingRepository(HRDbContext hRDbContext)
        {
            this.hRDbContext = hRDbContext;
        }
        public async Task<Buildings> AddBuilding(Buildings buildings)
        {
            var result = await this.hRDbContext.buildings.AddAsync(buildings);

            await this.hRDbContext.SaveChangesAsync();

            return result.Entity;
        }

        public async Task<IEnumerable<Buildings>> buildings()
        {
            var buildings = await this.hRDbContext.buildings.ToListAsync();

            return buildings;
        }

       

        public async Task<Buildings> DeleteBuilding(int id)
        {
            var result = await this.hRDbContext.buildings.FindAsync(id);

            if (result == null)
            {
                return null;
            }
            else
            {

                this.hRDbContext.buildings.Remove(result);

                await this.hRDbContext.SaveChangesAsync();

                return result;
            }
        }

        public async Task<Buildings> FindBuilding(int id)
        {
            var dep = await this.hRDbContext.buildings.SingleOrDefaultAsync(c => c.Id== id);
            return dep;
        }

        public async Task<Buildings> UpdateBuilding(Buildings buildings)
        {
            var result = await this.hRDbContext.buildings.FindAsync(buildings.Id);

            if (result == null)
            {
                return null;
            }
            else
            {
                result.BuildingName = buildings.BuildingName;
                result.Address = buildings.Address;
               

                this.hRDbContext.buildings.Update(result);

                await this.hRDbContext.SaveChangesAsync();

                return result;
            }
        }
    }
}
