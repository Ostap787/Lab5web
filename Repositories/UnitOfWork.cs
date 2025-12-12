using Lab5WebAPI.Data;
using Lab5WebAPI.Models;

namespace Lab5WebAPI.Repositories
{
    public class UnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public GenericRepository<Client> Clients { get; }
        public GenericRepository<Tour> Tours { get; }
        public GenericRepository<Booking> Bookings { get; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Clients = new GenericRepository<Client>(context);
            Tours = new GenericRepository<Tour>(context);
            Bookings = new GenericRepository<Booking>(context);
        }

        public async Task<bool> CompleteAsync() => await _context.SaveChangesAsync() > 0;
    }
}
