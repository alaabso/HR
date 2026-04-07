using Data.Models.Entities;
using EmployeeManagement.Data;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class ProfileRepository : IProfileBasic
    {
        private readonly HRDbContext hRDbContext;

        public ProfileRepository(HRDbContext hRDbContext)
        {
            this.hRDbContext = hRDbContext;
        }
        public async Task<Profile> AddProfile(Profile profile)
        {
            var result = await this.hRDbContext.profiles.AddAsync(profile);

            await this.hRDbContext.SaveChangesAsync();

            return result.Entity;
        }

        public async Task<Profile> DeleteProfile(int id)
        {
            var result = await this.hRDbContext.profiles.FindAsync(id);

            if (result == null)
            {
                return null;
            }
            else
            {

                this.hRDbContext.profiles.Remove(result);

                await this.hRDbContext.SaveChangesAsync();

                return result;
            }
        }

        public async Task<Profile> FindProfile(int id)
        {
            var profile = await this.hRDbContext.profiles.SingleOrDefaultAsync(p => p.EmployeeId == id);
            return profile;
        }

       

        public async Task<IEnumerable<Profile>> Profile()
        {
            var profiles = await this.hRDbContext.profiles.ToListAsync();

            return profiles;
        }

        public async Task<Profile> UpdateProfile(Profile Profile)
        {
            var result = await this.hRDbContext.profiles.FindAsync(Profile.Id);

            if (result == null)
            {
                return null;
            }
            else
            {
              result.EmployeeId= Profile.EmployeeId;
              result.Cellphone = Profile.Cellphone;
              result.Salary = Profile.Salary;
              result.Line   = Profile.Line;
                result.Email = Profile.Email;
                result.Calendar = Profile.Calendar;
                result.Nationality = Profile.Nationality;
                result.IspersonwithDisability= Profile.IspersonwithDisability;
                result.MarialStatus = Profile.MarialStatus;
                result.PayrollCurrenty = Profile.PayrollCurrenty;
                result.Overtimeapplicable = Profile.Overtimeapplicable;
                result.Gender = Profile.Gender;




                this.hRDbContext.profiles.Update(result);

                await this.hRDbContext.SaveChangesAsync();

                return result;
            }
        }
    }
}
