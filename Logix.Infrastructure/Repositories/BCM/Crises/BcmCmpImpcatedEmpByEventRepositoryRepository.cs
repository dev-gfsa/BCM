using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpImpcatedEmpByEventRepositoryRepository : GenericRepository<BcmCmpImpcatedEmpByEvent>, IBcmCmpImpcatedEmpByEventRepository
    {
        public BcmCmpImpcatedEmpByEventRepositoryRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
