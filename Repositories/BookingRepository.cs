using Lab5WebAPI.Data;
using Lab5WebAPI.Models;

namespace Lab5WebAPI.Repositories
{
    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        public BookingRepository(ApplicationDbContext db) : base(db) { }
    }
}
