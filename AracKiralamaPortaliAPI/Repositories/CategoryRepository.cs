using AracKiralamaPortaliAPI.Data;
using AracKiralamaPortaliAPI.Models;
using AracKiralamaPortaliAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaPortaliAPI.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Category>> GetAllWithVehicleCountAsync() =>
            await _context.Categories.Include(c => c.Vehicles).ToListAsync();
    }
}
