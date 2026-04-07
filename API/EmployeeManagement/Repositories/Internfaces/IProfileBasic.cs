using Data.Models.Entities;

namespace EmployeeManagement.Repositories.Internfaces
{
    public interface IProfileBasic
    {
        Task<IEnumerable<Profile>> Profile();

        Task<Profile> AddProfile(Profile profile);



        Task<Profile> FindProfile(int id);

        Task<Profile> UpdateProfile(Profile Profile);

        Task<Profile> DeleteProfile(int id);
    }
}
