using Data.Models.Entities;

namespace EmployeeManagement.Repositories.Internfaces
{
    public interface Ibuilding
    {
        Task<IEnumerable<Buildings>> buildings();

        Task<Buildings> AddBuilding(Buildings  buildings);

        Task<Buildings> FindBuilding(int id);

        Task<Buildings> UpdateBuilding(Buildings buildings);

        Task<Buildings> DeleteBuilding(int id);
    }
}
