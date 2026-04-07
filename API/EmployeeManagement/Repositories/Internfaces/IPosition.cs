using Data.Models.Entities;

namespace EmployeeManagement.Repositories.Internfaces
{
    public interface IPosition
    {

        Task<IEnumerable<Position>> Positions();

        Task<Position> AddPossition(Position position);

        Task<Position> FindPosition(int id);

        Task<IEnumerable<Job>> GetJobs();

        Task<Position> UpdatePosition(Position position);

        Task<Position> DeletePosition(int id);
    }
}
