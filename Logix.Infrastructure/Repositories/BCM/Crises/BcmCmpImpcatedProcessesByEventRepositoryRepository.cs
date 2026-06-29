using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpImpcatedProcessesByEventRepositoryRepository : GenericRepository<BcmCmpImpcatedProcessesByEvent>, IBcmCmpImpcatedProcessesByEventRepository
    {
        public BcmCmpImpcatedProcessesByEventRepositoryRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
