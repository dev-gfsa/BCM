using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpPlanDocumentRepository : GenericRepository<BcmBcpPlanDocument>, IBcmBcpPlanDocumentRepository //BcpPlanDocument 
    {
        public BcmBcpPlanDocumentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
