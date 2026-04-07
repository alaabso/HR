using Data.Models.Entities;

namespace EmployeeManagement.Repositories.Internfaces
{
    public interface IJob
    {
        Task<IEnumerable<Job>> Jobs();

        Task<IEnumerable<Titles>> GetTitles();
        Task<Job> AddJob(Job job);

        Task<Job> FindJob(int id);

        Task<Job> UpdateJob(Job job);

        Task<Job> DeleteJob(int id );
    }
}
