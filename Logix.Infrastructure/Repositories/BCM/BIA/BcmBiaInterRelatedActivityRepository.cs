using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaInterRelatedActivityRepository : GenericRepository<BcmBiaInterRelatedActivity>, IBcmBiaInterRelatedActivityRepository //BiaInterRelatedActivity 
    {
        public BcmBiaInterRelatedActivityRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
