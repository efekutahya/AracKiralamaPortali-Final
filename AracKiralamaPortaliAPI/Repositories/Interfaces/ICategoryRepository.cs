using AracKiralamaPortaliAPI.Models;

namespace AracKiralamaPortaliAPI.Repositories.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<IEnumerable<Category>> GetAllWithVehicleCountAsync();
    }
}
