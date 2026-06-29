using Logix.Application.Interfaces.IRepositories.BCM.CM;
using Logix.Domain.BCM.CM;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.CM
{
    public class BcmCmApprovalRepository : GenericRepository<BcmCmApproval>, IBcmCmApprovalRepository
    {
        public BcmCmApprovalRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
