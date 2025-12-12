using Lab5WebAPI.Data;
using Lab5WebAPI.Models;

namespace Lab5WebAPI.Repositories
{
    public class TourRepository : GenericRepository<Tour>, ITourRepository
    {
        public TourRepository(ApplicationDbContext db) : base(db) { }
    }
}
