using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaApprovalRepository : GenericRepository<BcmBiaApproval>, IBcmBiaApprovalRepository //BiaApproval 
    {
        public BcmBiaApprovalRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
