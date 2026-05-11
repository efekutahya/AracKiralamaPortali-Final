using AracKiralamaPortaliAPI.Data;
using AracKiralamaPortaliAPI.Models;
using AracKiralamaPortaliAPI.Repositories.Interfaces;

namespace AracKiralamaPortaliAPI.Repositories
{
    public class LocationRepository : GenericRepository<Location>, ILocationRepository
    {
        public LocationRepository(AppDbContext context) : base(context) { }
    }
}
