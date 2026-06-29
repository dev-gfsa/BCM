using Logix.Application.Interfaces.IRepositories.WH;
using Logix.Domain.WH;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WH
{
    public class WhInventoriesDetaileRepository : GenericRepository<WhInventoriesDetaile>, IWhInventoriesDetaileRepository
    {
        public WhInventoriesDetaileRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
