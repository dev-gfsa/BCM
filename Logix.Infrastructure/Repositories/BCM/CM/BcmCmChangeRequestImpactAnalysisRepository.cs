using Logix.Application.Interfaces.IRepositories.BCM.CM;
using Logix.Domain.BCM.CM;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.CM
{
    public class BcmCmChangeRequestImpactAnalysisRepository : GenericRepository<BcmCmChangeRequestImpactAnalysis>, IBcmCmChangeRequestImpactAnalysisRepository
    {
        public BcmCmChangeRequestImpactAnalysisRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
