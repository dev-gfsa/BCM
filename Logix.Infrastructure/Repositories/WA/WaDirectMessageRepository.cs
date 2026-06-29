using Logix.Application.Interfaces.IRepositories.WA;
using Logix.Domain.WA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WA
{
    public class WaDirectMessageRepository : GenericRepository<WaDirectMessage>, IWaDirectMessageRepository
    {
        public WaDirectMessageRepository(ApplicationDbContext context) : base(context)
        {
        }


    }
}
