using Logix.Application.Interfaces.IRepositories.WH;
using Logix.Domain.WH;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WH
{
    public class WhInventoryRepository : GenericRepository<WhInventory>, IWhInventoryRepository
    {
        public WhInventoryRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
