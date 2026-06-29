using Logix.Application.Interfaces.IRepositories.WH;
using Logix.Domain.WH;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WH
{
    public class WhItemRepository : GenericRepository<WhItem>, IWhItemRepository
    {
        public WhItemRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
