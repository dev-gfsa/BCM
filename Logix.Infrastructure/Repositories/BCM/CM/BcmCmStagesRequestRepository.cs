using Logix.Application.Interfaces.IRepositories.BCM.CM;
using Logix.Domain.BCM.CM;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.CM
{
    public class BcmCmStagesRequestRepository : GenericRepository<BcmCmStagesRequest>, IBcmCmStagesRequestRepository
    {
        public BcmCmStagesRequestRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
