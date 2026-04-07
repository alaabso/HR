using Data.Models.Entities;

namespace EmployeeManagement.Repositories.Internfaces
{
    public interface ITitles
    {
        Task<IEnumerable<Titles>> Titles();

        Task<Titles> Addtitle(Titles title);

        Task<Titles> FindTitle(int id);

        Task<Titles> UpdateTitle(Titles title);

        Task<Titles> DeleteTitle (int id);
    }
}
