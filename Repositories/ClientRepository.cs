using Lab5WebAPI.Data;
using Lab5WebAPI.Models;

namespace Lab5WebAPI.Repositories
{
    public class ClientRepository : GenericRepository<Client>, IClientRepository
    {
        public ClientRepository(ApplicationDbContext db) : base(db) { }
    }
}
