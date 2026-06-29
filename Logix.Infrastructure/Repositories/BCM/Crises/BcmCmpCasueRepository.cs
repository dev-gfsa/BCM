using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpCasueRepository : GenericRepository<BcmCmpCasue>, IBcmCmpCasueRepository

    {
        public BcmCmpCasueRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
